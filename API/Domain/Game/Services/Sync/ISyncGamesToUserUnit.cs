using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Services.Sync;

public interface ISyncGamesToUserUnit
{
	public Task SaveGamesToUserAsync(string userId, IEnumerable<Models.Game> games,
		List<GameFromStorefrontIdentifier> gamesFromStorefront,
		long storefrontId);
}