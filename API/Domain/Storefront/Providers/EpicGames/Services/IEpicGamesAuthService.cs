using API.Domain.Storefront.Providers.EpicGames.Models;

namespace API.Domain.Storefront.Providers.EpicGames.Services;

public interface IEpicGamesAuthService
{
	public Task<EpicAuthTokenResponse> GetAccessTokenFromEpicGamesAsync(string authCode);
	public Task<EpicAuthTokenResponse> RefreshFromEpicGamesAsync(string refreshCode);
	public Task<EpicTokenInfo> GetAccessTokenInfoAsync(string userId);
}