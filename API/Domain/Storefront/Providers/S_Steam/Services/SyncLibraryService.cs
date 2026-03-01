using API.Domain.Game.Mappers;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services;
using API.Domain.Game.Subdomain.GameOnStorefront.Services;
using API.Domain.Storefront.Providers.S_Steam.Mappers;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;
using API.Domain.Storefront.Services;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using IGDB.Models.ConstantTables;
using IGDB.Services.Games;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

public class SyncLibraryService(
	ISessionService sessionService,
	ISteamApiService steamApiService,
	IIgdbGameService igdbGameService,
	IGameService gameService,
	IGameOnStorefrontService gameOnStorefrontService,
	IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
	ILogger<SyncLibraryService> logger
) : ISyncLibraryService
{
	public async Task SyncAsync()
	{
		// Storefront connection is checked at this point
		var storefrontConnection = await sessionService.GetStorefrontConnectionAsync(Storefronts.Steam);

		/*
		 TODO: Create sync event in db (should happen outside this function)
		 */

		logger.LogDebug("Requesting games from steam");
		GetOwnedGamesOutput steamGames = await steamApiService.GetOwnedGamesAsync(new GetOwnedGamesInput
			{ SteamId = storefrontConnection!.Token, IncludePlayedFreeGames = false, IncludeAppInfo = true });

		if (steamGames.GameCount == 0)
		{
			logger.LogDebug("No games found on Steam");
			return;
		}

		var steamGameIds = steamGames.Games.Select(g => g.AppId.ToString()).ToList();
		var steamGameIdsNotYetSynced =
			(await gameOnStorefrontService.FilterAlreadySyncedOutsiderGameIdsAsync(steamGameIds, Storefronts.Steam)).ToList();
		
		logger.LogDebug("We already had {Count} games saved from Steam. Requesting {NewGameCount} new games.", steamGameIds.Count - steamGameIdsNotYetSynced.Count, steamGameIdsNotYetSynced.Count);
		
		logger.LogDebug("Requesting games from igdb");
		var igdbResults = await igdbGameService.GetGamesAsync(steamGameIdsNotYetSynced, ExternalGameSourceConst.Steam.Id);

		List<OutsideGameMapResult> outsideGameMapResult = IgdbExternalGameToGameMapper.MapMany(igdbResults.FoundGames).ToList();

		if (igdbResults.NotFoundGameIds.Any())
		{
			List<SteamGameDto> steamGamesNotFoundInIgdb =
				steamGames.Games.Where(g => igdbResults.NotFoundGameIds.Contains(g.AppId.ToString())).ToList();
			
			logger.LogDebug("We found {Count} games on Steam that are not in IGDB. Saving them.", steamGamesNotFoundInIgdb.Count);

			outsideGameMapResult.AddRange(SteamGameToGameMapper.MapMany(steamGamesNotFoundInIgdb));
		}

		var gamesToSave= outsideGameMapResult.Select(gamesToSave => gamesToSave.Game).ToList();
		List<Game.Models.Game> savedGames = (await gameService.CreateManyAsync(gamesToSave)).ToList();
		
		logger.LogDebug("Saved {Count} games", savedGames.Count);

		Dictionary<string, long> steamGameIdToGameIdMap = outsideGameMapResult.ToDictionary(x => x.OriginalGameId, x => x.Game.Id);
		logger.LogDebug("Saving games to Steam storefront");
		await gameOnStorefrontService.SaveGamesToStorefrontAsync(steamGameIdToGameIdMap, Storefronts.Steam);
		
		logger.LogDebug("Saving games to user");
		await userOwnedGameOnStorefrontService.SaveToCurrentUserAsync(savedGames, Storefronts.Steam);
	}
}