using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;

public interface ISteamApiService
{
	public Task<GetOwnedGamesOutput> GetOwnedGamesAsync(GetOwnedGamesInput input);
}