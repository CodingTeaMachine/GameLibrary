using System.Collections.Specialized;
using System.Text.Json;
using System.Web;
using IGDB.Models.Auth;
using Microsoft.Extensions.Logging;

namespace IGDB.Services.Auth;

public class IgdbAuthService(HttpClient httpClient, ILogger<IgdbAuthService> logger) : IIgdbAuthService
{
	/// <summary>
	/// 
	/// </summary>
	/// <param name="input"></param>
	/// <exception cref="HttpRequestException">Thrown when IGDB response is not 200</exception>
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
		
		logger.LogInformation("Requesting IGDB login: {Url}", urlBuilder.ToString());
		
		var response = await httpClient.PostAsync(urlBuilder.ToString(), null);
		
		logger.LogInformation("IGDB returned a response: {StatusCode}", response.StatusCode);
		
		response.EnsureSuccessStatusCode();
		
		var contentStream = await response.Content.ReadAsStreamAsync();
		var result = await JsonSerializer.DeserializeAsync<LoginOutput>(contentStream);

		if (result == null)
		{
			logger.LogError("IGDB didn't return a valid response!");
			throw new JsonException("Could not deserialize IGDB login response");
		}
		
		logger.LogInformation("IGDB login successful!");
		return result;
	}
	
	private static NameValueCollection GetLoginQuery(LoginInput input) {
		var query = HttpUtility.ParseQueryString(string.Empty);
		
		query["client_id"] = input.ClientId;
		query["client_secret"] = input.ClientSecret;
		query["grant_type"] = "client_credentials";
		
		return query;
		
	} 
}