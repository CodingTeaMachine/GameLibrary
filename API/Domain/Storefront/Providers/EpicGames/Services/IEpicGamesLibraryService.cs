namespace API.Domain.Storefront.Providers.EpicGames.Services;

public interface IEpicGamesLibraryService
{
	public Task GetOwnedGamesAsync();
}