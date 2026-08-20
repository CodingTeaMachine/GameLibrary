using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Handlers.Sync;

public interface ISyncStorefrontHandler
{
	long StorefrontId { get; }

	Task<StorefrontGameListOutput> GetGamesAsync(string userId);

	Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(
		IEnumerable<GameFromStorefrontIdentifier> originalGameIdentifiers);

	Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games);
}