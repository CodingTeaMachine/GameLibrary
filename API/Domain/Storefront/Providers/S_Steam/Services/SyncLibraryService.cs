using API.Data;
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
using API.Domain.User.SyncLibraryEvent.Models;
using API.Domain.User.SyncLibraryEvent.Services;
using IGDB.Models.ConstantTables;
using IGDB.Services.Games;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

public class SyncLibraryService(
	ISteamApiService steamApiService,
	IIgdbGameService igdbGameService,
	IGameService gameService,
	IGameOnStorefrontService gameOnStorefrontService,
	IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
	GameLibraryDbContext dbContext,
	ILogger<SyncLibraryService> logger
) : ISyncLibraryService
{
	public async Task SyncAsync(string authToken)
	{

		#region GET GAMES FROM STEAM

		logger.LogDebug("Requesting games from steam");
		GetOwnedGamesOutput steamGames = await steamApiService.GetOwnedGamesAsync(new GetOwnedGamesInput
			{ SteamId = authToken, IncludePlayedFreeGames = false, IncludeAppInfo = true });

		if (steamGames.GameCount == 0)
		{
			logger.LogWarning("No games found on Steam");
			return;
		}

		var steamGameIds = steamGames.Games.Select(g => g.AppId.ToString()).ToList();
		var steamGameIdsNotYetSynced =
			(await gameOnStorefrontService.FilterAlreadySyncedOutsiderGameIdsAsync(steamGameIds, Storefronts.Steam))
			.ToList();

		logger.LogDebug("We already had {Count} games saved from Steam. Requesting {NewGameCount} new games.",
			steamGameIds.Count - steamGameIdsNotYetSynced.Count, steamGameIdsNotYetSynced.Count);

		#endregion

		#region GET GAMES FROM IGDB

		logger.LogDebug("Requesting games from igdb");
		var igdbResults =
			await igdbGameService.GetGamesAsync(steamGameIdsNotYetSynced, ExternalGameSourceConst.Steam.Id);

		List<OutsideGameMapResult> outsideGameMapResult =
			IgdbExternalGameToGameMapper.MapMany(igdbResults.FoundGames).ToList();

		#endregion

		#region MAP STEAM GAMES NOT FOUND IN IGDB

		if (igdbResults.NotFoundGameIds.Any())
		{
			List<SteamGameDto> steamGamesNotFoundInIgdb =
				steamGames.Games.Where(g => igdbResults.NotFoundGameIds.Contains(g.AppId.ToString())).ToList();

			logger.LogDebug("We found {Count} games on Steam that are not in IGDB. Saving them.",
				steamGamesNotFoundInIgdb.Count);

			outsideGameMapResult.AddRange(SteamGameToGameMapper.MapMany(steamGamesNotFoundInIgdb));
		}

		#endregion

		#region SAVE SYNC RESULTS

		await using var transaction = await dbContext.Database.BeginTransactionAsync();

		try
		{
			///// SAVE THE NEW GAMES TO THE DB

			var gamesToSave = outsideGameMapResult.Select(gamesToSave => gamesToSave.Game).ToList();
			List<Game.Models.Game> savedGames = (await gameService.CreateManyAsync(gamesToSave)).ToList();

			logger.LogDebug("Saved {Count} games", savedGames.Count);

			///// SAVE THE GAMES TO THE STOREFRONT

			Dictionary<string, long> steamGameIdToGameIdMap =
				outsideGameMapResult.ToDictionary(x => x.OriginalGameId, x => x.Game.Id);
			logger.LogDebug("Saving games to Steam storefront");
			await gameOnStorefrontService.SaveGamesToStorefrontAsync(steamGameIdToGameIdMap, Storefronts.Steam);


			///// SAVE THE GAMES TO THE USER

			logger.LogDebug("Saving games to user");
			await userOwnedGameOnStorefrontService.SaveToCurrentUserAsync(savedGames, Storefronts.Steam);

			await transaction.CommitAsync();
		}
		catch (Exception e)
		{
			await transaction.RollbackAsync();
			logger.LogError(e, "Error saving games to database");
			throw;
		}

		#endregion
	}
}