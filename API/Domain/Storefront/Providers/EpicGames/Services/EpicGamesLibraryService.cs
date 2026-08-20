using System.Net.Http.Headers;
using System.Text.Json;
using System.Web;
using API.Domain.Storefront.Providers.EpicGames.Models;
using Microsoft.IdentityModel.Protocols.Configuration;

namespace API.Domain.Storefront.Providers.EpicGames.Services;

public class EpicGamesLibraryService : IEpicGamesLibraryService
{
	private const string Country = "US"; // TODO: I think the user object contains this
	private const string Locale = "en"; // TODO: I think we can use our i18n code for this

	public EpicGamesLibraryService(HttpClient client, IConfiguration configuration)
	{
		UnrealEngineVersion = configuration["Storefronts:EpicGames:UnrealEngineVersion"] ??
		                      "11.0.1-14907503+++Portal+Release-Live";
		WindowsVersion = configuration["Storefronts:EpicGames:WindowsVersion"] ?? "10.0.19041.1.256.64bit";

		LibraryHost = configuration["Storefronts:EpicGames:LibraryHost"] ??
		              "library-service.live.use1a.on.epicgames.com";
		CatalogHost = configuration["Storefronts:EpicGames:CatalogHost"] ??
		              "catalog-public-service-prod06.ol.epicgames.com";

		ClientId = configuration["Storefronts:EpicGames:ClientId"] ??
		           throw new InvalidConfigurationException("Storefronts:EpicGames:ClientId is not set");

		Client = client;
	}


	private HttpClient Client { get; init; }

	private string UnrealEngineVersion { get; init; }
	private string WindowsVersion { get; init; }
	private string UserAgent => $"UELauncher/{UnrealEngineVersion} Windows/{WindowsVersion}";
	private string LibraryHost { get; init; }
	private string CatalogHost { get; init; }
	private string ClientId { get; init; }


	public void InitializeAsync(string accessToken)
	{
		Client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent);
		Client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
	}

	public async Task<List<EpicLibraryResponseItem>> GetOwnedGamesAsync()
	{
		List<EpicLibraryResponseItem> allGames = [];
		string? cursor = null;

		while (true)
		{
			var query = HttpUtility.ParseQueryString(string.Empty);
			query["includeMetadata"] = "true";

			// This is used for pagination
			if (cursor != null)
				query["cursor"] = cursor;

			var urlBuilder = new UriBuilder
			{
				Scheme = "https",
				Host = LibraryHost,
				Path = "library/api/public/items",
				Query = query.ToString()
			};

			var response = await Client.GetAsync(urlBuilder.ToString());

			response.EnsureSuccessStatusCode();

			var responseBody = await response.Content.ReadFromJsonAsync<EpicLibraryResponse>();

			if (responseBody == null)
				throw new InvalidOperationException("Error requesting games from Epic Games"); // TODO: i18n

			allGames.AddRange(responseBody.Records);

			if (responseBody.ResponseMetadata is not { HasNextCursor: true })
				break;

			cursor = responseBody.ResponseMetadata.NextCursor;
		}

		return allGames;
	}

	public async Task<Dictionary<string, EpicGameInfoResponeItem>> GetGameInfoAsync(string @namespace,
		List<string> catalogItemIdList)
	{
		var query = catalogItemIdList
			.Select(id => $"id={Uri.EscapeDataString(id)}")
			.Append("includeMainGameDetails=true")
			.Append($"country={Uri.EscapeDataString(Country)}")
			.Append($"locale={Uri.EscapeDataString(Locale)}");

		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = CatalogHost,
			Path = $"catalog/api/shared/namespace/{@namespace}/bulk/items",
			Query = string.Join('&', query)
		};

		var response = await Client.GetAsync(urlBuilder.ToString());

		response.EnsureSuccessStatusCode();

		try
		{
			return await response.Content.ReadFromJsonAsync<Dictionary<string, EpicGameInfoResponeItem>>() ?? [];
		}
		catch (JsonException e)
		{
			Console.WriteLine(e);
			throw;
		}
	}
}