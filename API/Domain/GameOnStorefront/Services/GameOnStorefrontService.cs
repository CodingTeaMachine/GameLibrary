using API.Data;
using IGDB.Client.Models.Sync;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.GameOnStorefront.Services;

public class GameOnStorefrontService(GameLibraryDbContext dbContext)
	: IGameOnStorefrontService
{
	public async Task SaveGamesToStorefrontAsync(Dictionary<string, long> gameIdMap, long storefrontId)
	{
		var gamesOnStoreFrontToSave = gameIdMap
			.Select(gameIdKvp =>
				new Models.GameOnStorefront
				{
					StorefrontGameId = gameIdKvp.Key,
					GameId = gameIdKvp.Value,
					StorefrontId = storefrontId
				}).ToList();

		await dbContext.GameOnStorefronts.AddRangeAsync(gamesOnStoreFrontToSave);
	}

	public async Task<IEnumerable<Models.GameOnStorefront>> GetLocalGamesFromOutsideGameIdListAsync(
		IEnumerable<string> outsideGameIds)
	{
		return await dbContext.GameOnStorefronts
			.Where(gos => outsideGameIds.Contains(gos.StorefrontGameId))
			.ToListAsync();
	}

	public async Task<List<GameFromStorefrontIdentifier>> FilterAlreadySyncedOutsiderGameIdsAsync(
		List<GameFromStorefrontIdentifier> gamesFromStorefront)
	{
		var outsideGameIds = gamesFromStorefront.Select(g => g.GameId);

		var existingIds = await dbContext.GameOnStorefronts
			.Where(x => outsideGameIds.Contains(x.StorefrontGameId))
			.Select(x => x.StorefrontGameId)
			.ToListAsync();

		return gamesFromStorefront.Where(g => !existingIds.Contains(g.GameId)).ToList();
	}
}