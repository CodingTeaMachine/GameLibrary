using System.Collections.Specialized;
using System.Text.Json;
using System.Web;
using IGDB.Client.Models.Auth;
using Microsoft.Extensions.Logging;

namespace IGDB.Client.Services.Auth;

public class IgdbAuthService(HttpClient httpClient, ILogger<IgdbAuthService> logger) : IIgdbAuthService
{
	/// <summary>
	/// 
	/// </summary>
	/// <param name="input"></param>
	/// <exception cref="HttpRequestException">Thrown when IGDB.Client response is not 200</exception>
	/// <returns></returns>
	public async Task<LoginOutput> LoginAsync(LoginInput input)
	{
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = "id.twitch.tv",
			Path = "oauth2/token",
			Query = GetLoginQuery(input).ToString()
		};

		logger.LogInformation("Requesting IGDB.Client login: {Url}", urlBuilder.ToString());

		var response = await httpClient.PostAsync(urlBuilder.ToString(), null);

		logger.LogInformation("IGDB.Client returned a response: {StatusCode}", response.StatusCode);

		response.EnsureSuccessStatusCode();

		var contentStream = await response.Content.ReadAsStreamAsync();
		var result = await JsonSerializer.DeserializeAsync<LoginOutput>(contentStream);

		if (result == null)
		{
			logger.LogError("IGDB.Client didn't return a valid response!");
			throw new JsonException("Could not deserialize IGDB.Client login response");
		}

		logger.LogInformation("IGDB.Client login successful!");
		return result;
	}

	private static NameValueCollection GetLoginQuery(LoginInput input)
	{
		var query = HttpUtility.ParseQueryString(string.Empty);

		query["client_id"] = input.ClientId;
		query["client_secret"] = input.ClientSecret;
		query["grant_type"] = "client_credentials";

		return query;
	}
}