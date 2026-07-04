using System.Net.Http.Headers;
using System.Web;
using Microsoft.IdentityModel.Protocols.Configuration;

namespace API.Domain.Storefront.Providers.EpicGames.Services;

public class EpicGamesLibraryService : IEpicGamesLibraryService
{
	public EpicGamesLibraryService(HttpClient client, IConfiguration configuration)
	{
		UnrealEngineVersion = configuration["Storefronts:EpicGames:UnrealEngineVersion"] ??
		                      "11.0.1-14907503+++Portal+Release-Live";
		WindowsVersion = configuration["Storefronts:EpicGames:WindowsVersion"] ?? "10.0.19041.1.256.64bit";
		BaseHost = configuration["Storefronts:EpicGames:LibraryHost"] ?? "library-service.live.use1a.on.epicgames.com";
		ClientId = configuration["Storefronts:EpicGames:ClientId"] ??
		           throw new InvalidConfigurationException("Storefronts:EpicGames:ClientId is not set");

		Client = client;
		Client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
		Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "");
	}

	private HttpClient Client { get; init; }

	private string UnrealEngineVersion { get; init; }
	private string WindowsVersion { get; init; }
	private string UserAgent => $"UELauncher/{UnrealEngineVersion} Windows/{WindowsVersion}";
	private string BaseHost { get; init; }

	private string ClientId { get; init; }


	public async Task GetOwnedGamesAsync()
	{
		var query = HttpUtility.ParseQueryString(string.Empty);

		query.Add("includeMetadata", "true");

		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = BaseHost,
			Path = "library/api/public/items",
			Query = query.ToString()
		};

		var response = await Client.GetAsync(urlBuilder.ToString());

		response.EnsureSuccessStatusCode();

		var responseBody = await response.Content.ReadAsStringAsync();
		Console.WriteLine(responseBody);
	}
}