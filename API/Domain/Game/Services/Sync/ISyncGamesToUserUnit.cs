namespace API.Domain.Game.Services.Sync;

public interface ISyncGamesToUserUnit
{
	public Task SaveGamesToUserAsync(IEnumerable<Models.Game> games, List<string> gameIds, long storefrontId);
}