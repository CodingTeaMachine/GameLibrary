using API.Domain.Game.Models.Sync;

namespace API.Domain.Storefront.Providers.S_Igdb.Handlers;

public interface ISyncIgdbHandler
{
	Task<IgdbGetGamesOutput> GetGamesAsync(List<string> outsideGameIds, long storefrontId);
	
	Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games);
}