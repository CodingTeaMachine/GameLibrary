namespace API.Domain.Game.Services.Sync;

public interface ISyncGamesToUserUnit
{
	public Task SaveGamesToUserAsync(string userId, IEnumerable<Models.Game> games, List<string> gameIds,
		long storefrontId);
}