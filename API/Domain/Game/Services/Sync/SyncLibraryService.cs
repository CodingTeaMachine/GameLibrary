using API.Data;
using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Resolvers;
using API.Domain.Game.Subdomain.GameOnStorefront.Services;
using API.Domain.Storefront.Providers.S_Igdb.Handlers;
using API.Domain.User.OwnedGames.Services;

namespace API.Domain.Game.Services.Sync;

public class SyncLibraryService(
	ISyncStorefrontHandlerResolver storefrontHandlerResolver,
	IGameOnStorefrontService gameOnStorefrontService,
	ISyncIgdbHandler syncIgdbHandler,
	IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
	IGameService gameService,
	GameLibraryDbContext dbContext,
	ILogger<SyncLibraryService> logger
	) : ISyncLibraryService
{

	public async Task SyncAsync(long storefrontId)
	{
		var storefrontHandler = storefrontHandlerResolver.Resolve(storefrontId);
		
		StorefrontGameListOutput gamesFromStorefront = await storefrontHandler.GetGamesAsync();
		
		List<OutsideGameMapResult> gamesToSave = await SyncGamesFromStorefrontAsync(gamesFromStorefront, storefrontId, storefrontHandler);
		
		await using var transaction = await dbContext.Database.BeginTransactionAsync();
		
		try
		{
			await gameService.CreateManyAsync(gamesToSave.Select(g => g.Game));
			
			await userOwnedGameOnStorefrontService.SaveToCurrentUserAsync(gamesFromStorefront.GameIds, storefrontId);

			await transaction.CommitAsync();
		}
		catch (Exception e)
		{
			await transaction.RollbackAsync();
			logger.LogError(e, "Error saving games to database");
			throw;
		}
		
	}

	private async Task<List<OutsideGameMapResult>> SyncGamesFromStorefrontAsync(StorefrontGameListOutput gamesFromStorefront, long storefrontId, ISyncStorefrontHandler storefrontHandler)
	{
		var gameIdsNotYetSynced =
			(await gameOnStorefrontService.FilterAlreadySyncedOutsiderGameIdsAsync(gamesFromStorefront.GameIds, storefrontId))
			.ToList();
		
		logger.LogDebug("We already had {Count} games saved from storefront ({StorefrontId}). Requesting {NewGameCount} new games.",
			gamesFromStorefront.GameIds.Count - gameIdsNotYetSynced.Count, storefrontId, gameIdsNotYetSynced.Count);
		
		logger.LogDebug("Requesting games from igdb");

		List<OutsideGameMapResult> gamesToSave = [];

		IgdbGetGamesOutput igdbGameMapResult = await syncIgdbHandler.GetGamesAsync(gameIdsNotYetSynced, storefrontId);
		List<OutsideGameMapResult> gamesWithCoverIdSet = await syncIgdbHandler.SaveGameImagesAsync(igdbGameMapResult.FoundGames.ToList());
		
		gamesToSave.AddRange(gamesWithCoverIdSet);
		
		if (igdbGameMapResult.NotFoundGameIds.Any())
		{
			IEnumerable<OutsideGameMapResult> gamesEnrichedByStorefront = await storefrontHandler.EnrichGamesAsync(igdbGameMapResult.NotFoundGameIds);
			List<OutsideGameMapResult> gamesEnrichedByStorefrontWithCoverIdSet = await storefrontHandler.SaveGameImagesAsync(gamesEnrichedByStorefront.ToList());
			
			gamesToSave.AddRange(gamesEnrichedByStorefrontWithCoverIdSet);
		}
		
		return gamesToSave;
	}
}