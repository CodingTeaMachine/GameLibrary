using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Game.Subdomain.GameOnStorefront.Services;

public class GameOnStorefrontService
	(GameLibraryDbContext dbContext)
	: IGameOnStorefrontService
{
	public async Task SaveGamesToStorefrontAsync(Dictionary<string, long> gameIdMap, long storefrontId)
	{
		
		var gamesOnStoreFrontToSave = gameIdMap
			.Select(gameIdKvp =>
				new Models.GameOnStorefront
				{
					OutsideGameId = gameIdKvp.Key,
					GameId = gameIdKvp.Value,
					StorefrontId = storefrontId
				}).ToList();

		await dbContext.GameOnStorefronts.AddRangeAsync(gamesOnStoreFrontToSave);
	}

	public async Task<IEnumerable<Models.GameOnStorefront>> GetLocalGamesFromOutsideGameIdListAsync(IEnumerable<string> outsideGameIds)
	{
		return await dbContext.GameOnStorefronts
			.Where(gos => outsideGameIds.Contains(gos.OutsideGameId))
			.ToListAsync();
	}

	public async Task<IEnumerable<string>> FilterAlreadySyncedOutsiderGameIdsAsync(List<string> outsideGameIds, long storefrontId)
	{
		var existingIds = await dbContext.GameOnStorefronts
			.Where(x => outsideGameIds.Contains(x.OutsideGameId))
			.Select(x => x.OutsideGameId)
			.ToListAsync();
		
		return outsideGameIds.Except(existingIds).ToList();
	}
}