using IGDB.Client.Models.Sync;

namespace API.Domain.GameOnStorefront.Services;

public interface IGameOnStorefrontService
{
	Task SaveGamesToStorefrontAsync(Dictionary<string, long> gameIdMap, long storefrontId);

	Task<IEnumerable<Models.GameOnStorefront>> GetLocalGamesFromOutsideGameIdListAsync(
		IEnumerable<string> outsideGameIds);

	Task<List<GameFromStorefrontIdentifier>> FilterAlreadySyncedOutsiderGameIdsAsync(
		List<GameFromStorefrontIdentifier> gamesFromStorefront);
}