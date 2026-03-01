using API.Domain.Game.Mappers;
using API.Domain.Game.Services;
using API.Domain.Game.Subdomain.GameOnStorefront.Services;
using API.Domain.Storefront.Providers.S_Steam.Mappers;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;
using API.Domain.Storefront.Services;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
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
		var localGamesOnSteam = await gameOnStorefrontService.GetLocalGamesFromOutsideGameIdListAsync(steamGameIds);
		var localGameIds = localGamesOnSteam.Select(g => g.GameId);

		var steamGameIdsToSearch =
			(await userOwnedGameOnStorefrontService.FilterGamesSavedToUserAsync(
				localGameIds,
				storefrontConnection.UserId,
				Storefronts.Steam
			)).ToList();
		
		logger.LogDebug("We already had {Count} games saved from Steam. Requesting {NewGameCount} new games.", steamGameIds.Count - steamGameIdsToSearch.Count, steamGameIdsToSearch.Count);
		
		logger.LogDebug("Requesting games from igdb");
		var igdbResults = await igdbGameService.GetGamesAsync(steamGameIdsToSearch);

		List<Game.Models.Game> gamesToSave = IgdbExternalGameToGameMapper.MapMany(igdbResults.FoundGames).ToList();

		if (igdbResults.NotFoundGameIds.Any())
		{
			List<SteamGameDto> steamGamesNotFoundInIgdb =
				steamGames.Games.Where(g => !igdbResults.NotFoundGameIds.Contains(g.AppId)).ToList();
			
			logger.LogDebug("We found {Count} games on Steam that are not in IGDB. Saving them.", steamGamesNotFoundInIgdb.Count);

			gamesToSave.AddRange(SteamGameToGameMapper.MapMany(steamGamesNotFoundInIgdb));
		}

		List<Game.Models.Game> savedGames = (await gameService.CreateManyAsync(gamesToSave)).ToList();
		logger.LogDebug("Saved {Count} games", savedGames.Count);

		Dictionary<string, long> steamGameIdToGameIdMap =
			SteamGameIdToGameIdMapper.MapMany(steamGames.Games, savedGames);
		logger.LogDebug("Saving games to Steam storefront");
		await gameOnStorefrontService.SaveGamesToStorefrontAsync(steamGameIdToGameIdMap, Storefronts.Steam);

		logger.LogDebug("Saving games to user");
		await userOwnedGameOnStorefrontService.SaveToCurrentUserAsync(savedGames, Storefronts.Steam);
	}
}