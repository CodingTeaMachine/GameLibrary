using API.Domain.Game.Models.Sync;
using IGDB.Client.Models.Sync;

namespace API.Domain.Storefront.Providers.Igdb.Handlers;

public interface ISyncIgdbHandler
{
	Task<IgdbGetGamesOutput> GetGamesAsync(List<GameFromStorefrontIdentifier> outsideGames, long storefrontId);

	Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games);
}