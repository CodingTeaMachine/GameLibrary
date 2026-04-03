namespace API.Domain.Game.Subdomain.GameOnStorefront.Services;

public interface IGameOnStorefrontService
{
	Task SaveGamesToStorefrontAsync(Dictionary<string, long> gameIdMap, long storefrontId);
	
	Task<IEnumerable<Models.GameOnStorefront>> GetLocalGamesFromOutsideGameIdListAsync(IEnumerable<string> outsideGameIds);
	Task<IEnumerable<string>> FilterAlreadySyncedOutsiderGameIdsAsync(List<string> outsideGameIds, long storefrontId);
}