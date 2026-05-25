using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Handlers.Sync;

public interface ISyncStorefrontHandler
{
	long StorefrontId { get; }

	Task<StorefrontGameListOutput> GetGamesAsync(string userId);

	/// <summary>
	/// 
	/// </summary>
	/// <param name="game">The first parameter in the tuple is the game object to enrich; the second one is the original gameId on the storefront</param>
	/// <returns></returns>
	Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<OutsideGameMapResult> game);

	Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<string> originalGameIdList);

	Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games);
}