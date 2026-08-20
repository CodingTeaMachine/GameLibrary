using API.Domain.Storefront.Providers.EpicGames.Models;

namespace API.Domain.Storefront.Providers.EpicGames.Services;

public interface IEpicGamesLibraryService
{
	public void InitializeAsync(string accessToken);

	public Task<List<EpicLibraryResponseItem>> GetOwnedGamesAsync();

	public Task<Dictionary<string, EpicGameInfoResponeItem>> GetGameInfoAsync(string @namespace,
		List<string> catalogItemIdList);
}