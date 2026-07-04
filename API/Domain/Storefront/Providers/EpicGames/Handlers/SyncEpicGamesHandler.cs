using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using API.Domain.Storefront.Providers.EpicGames.Services;

namespace API.Domain.Storefront.Providers.EpicGames.Handlers;

public class SyncEpicGamesHandler(
	IEpicGamesLibraryService epicGamesLibraryService,
	ILogger<SyncEpicGamesHandler> logger
) : ISyncStorefrontHandler
{
	public long StorefrontId => Storefronts.EpicGamesStore;

	public async Task<StorefrontGameListOutput> GetGamesAsync(string userId)
	{
		await epicGamesLibraryService.GetOwnedGamesAsync();
		throw new NotImplementedException();
	}

	public Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<OutsideGameMapResult> game)
	{
		throw new NotImplementedException();
	}

	public Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<string> originalGameIdList)
	{
		throw new NotImplementedException();
	}

	public Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games)
	{
		throw new NotImplementedException();
	}
}