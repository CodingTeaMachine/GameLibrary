using API.Domain.Storefront.Providers.Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.Steam.Services.SteamAPI;

public interface ISteamApiService
{
	public Task<GetOwnedGamesOutput> GetOwnedGamesAsync(GetOwnedGamesInput input);
	
	public Task<Stream> GetCoverImageAsync(string gameId);
	
	/// <summary>
	/// This is only used when Cover Image is not available
	/// </summary>
	/// <param name="gameId"></param>
	/// <returns></returns>
	public Task<Stream> GetHeaderImageAsync(string gameId);
}