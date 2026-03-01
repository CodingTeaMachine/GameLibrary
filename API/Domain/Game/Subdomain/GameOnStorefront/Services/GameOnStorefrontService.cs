using API.Data;
using DbCommon.Repositories;

namespace API.Domain.Game.Subdomain.GameOnStorefront.Services;

public class GameOnStorefrontService
	(GenericRepository<Models.GameOnStorefront, GameLibraryDbContext> repository)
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

		await repository.InsertManyAsync(gamesOnStoreFrontToSave);
	}

	public async Task<IEnumerable<Models.GameOnStorefront>> GetLocalGamesFromOutsideGameIdListAsync(IEnumerable<string> outsideGameIds)
	{
		return await repository.ListAsync(filter: gos => outsideGameIds.Contains(gos.OutsideGameId));
	}
}