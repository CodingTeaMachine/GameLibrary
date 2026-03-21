using System.Security.Authentication;
using System.Text.Json;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;

public class SteamApiService(HttpClient httpClient, ILogger<SteamApiService> logger) : ISteamApiService
{
	public async Task<GetOwnedGamesOutput> GetOwnedGamesAsync(GetOwnedGamesInput input)
	{
		var query = input.ToQueryParams();
		query.Add("key", GetSteamKey());
		
		var urlBuilder = new UriBuilder
		{
			Scheme = "http",
			Host = "api.steampowered.com",
			Path = "IPlayerService/GetOwnedGames/v0001",
			Query = query.ToString()
		};

		logger.LogInformation("Requesting owned games from Steam: {Url}", urlBuilder.ToString());
		
		var response = await httpClient.GetAsync(urlBuilder.ToString());
		
		logger.LogInformation("Steam returned a response: {StatusCode}", response.StatusCode);
		
		response.EnsureSuccessStatusCode();
		
		var contentStream = await response.Content.ReadAsStreamAsync();

		var result = await JsonSerializer.DeserializeAsync<SteamResponse<GetOwnedGamesOutput>>(contentStream);

		if (result == null)
		{
			logger.LogError("Steam didn't return a valid response!");
			throw new InvalidOperationException("Steam didn't return a valid response!"); // TODO: i18n
		}

		return result.Response;
	}

	public Task<Stream> GetCoverImageAsync(string gameId)
	{
		
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = "cdn.cloudflare.steamstatic.com",
			Path = $"steam/apps/{gameId}/library_600x900.jpg",
		};
		
		logger.LogInformation("Requesting games cover from Steam: {Url}", urlBuilder.ToString());
		
		return httpClient.GetStreamAsync(urlBuilder.ToString());
	}

	public Task<Stream> GetHeaderImageAsync(string gameId)
	{
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = "shared.fastly.steamstatic.com",
			Path = $"store_item_assets/steam/apps/{gameId}/header.jpg",
		};
		
		logger.LogInformation("Requesting games cover from Steam: {Url}", urlBuilder.ToString());
		
		return httpClient.GetStreamAsync(urlBuilder.ToString());
	}

	private string GetSteamKey()
	{
		var steamKey = Environment.GetEnvironmentVariable("STEAM_KEY");

		if (steamKey == null)
			throw new AuthenticationException("STEAM_KEY environment variable is not set!");

		return steamKey;
	}
}