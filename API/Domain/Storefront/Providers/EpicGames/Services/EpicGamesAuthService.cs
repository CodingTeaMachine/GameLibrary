using System.Net.Http.Headers;
using System.Text;
using API.Domain.Storefront.Providers.EpicGames.Models;
using API.Domain.StorefrontConnection.Services;
using API.Domain.User.Session.Services;

namespace API.Domain.Storefront.Providers.EpicGames.Services;

public class EpicGamesAuthService(
	IConfiguration configuration,
	HttpClient client,
	IStorefrontConnectionService storefrontConnectionService,
	ISessionService sessionService,
	ILogger<EpicGamesAuthService> log
) : IEpicGamesAuthService
{
	private string BaseHost { get; } = configuration["Storefronts:EpicGames:AuthHost"] ??
	                                   "/account-public-service-prod03.ol.epicgames.com";

	private string OauthHost { get; } = configuration["Storefronts:EpicGames:OauthHost"] ??
	                                    "account-public-service-prod03.ol.epicgames.com";

	private string ClientId { get; } = configuration["Storefronts:EpicGames:ClientId"] ?? string.Empty;
	private string ClientSecret { get; } = configuration["Storefronts:EpicGames:ClientSecret"] ?? string.Empty;

	public async Task<EpicAuthTokenResponse> GetAccessTokenFromEpicGamesAsync(string authCode)
	{
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = BaseHost,
			Path = "/account/api/oauth/token",
		};

		var formData = new Dictionary<string, string>
		{
			["grant_type"] = "authorization_code",
			["token_type"] = "eg1",
			["code"] = authCode,
		};

		using var content = new FormUrlEncodedContent(formData);
		using var request = new HttpRequestMessage(HttpMethod.Post, urlBuilder.ToString());
		request.Content = content;
		request.Headers.Authorization = GetBasicAuthHeader();

		log.LogDebug(
			$"{nameof(GetAccessTokenFromEpicGamesAsync)} >> Calling Epic Games API with: {content.ReadAsStringAsync()}");

		var response = await client.SendAsync(request);
		response.EnsureSuccessStatusCode();

		var responseBody = await response.Content.ReadFromJsonAsync<EpicAuthTokenResponse>();

		if (responseBody == null)
		{
			log.LogWarning(
				$"{nameof(GetAccessTokenFromEpicGamesAsync)} >> Error deserializing Epic Game Access Token response");
			throw new InvalidOperationException("Error deserializing Epic Game Access Token response"); // TODO : i18n
		}

		return responseBody;
	}

	public async Task<EpicAuthTokenResponse> RefreshFromEpicGamesAsync(string refreshCode)
	{
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = BaseHost,
			Path = "/account/api/oauth/token",
		};

		var formData = new Dictionary<string, string>
		{
			["grant_type"] = "refresh_token",
			["token_type"] = "eg1",
			["refresh_token"] = refreshCode,
		};

		using var content = new FormUrlEncodedContent(formData);

		using var request = new HttpRequestMessage(HttpMethod.Post, urlBuilder.ToString());
		request.Content = content;
		request.Headers.Authorization = GetBasicAuthHeader();

		log.LogDebug(
			$"{nameof(RefreshFromEpicGamesAsync)} >> Calling Epic Games API with: {content.ReadAsStringAsync()}");

		var response = await client.SendAsync(request);
		response.EnsureSuccessStatusCode();

		var responseBody = await response.Content.ReadFromJsonAsync<EpicAuthTokenResponse>();

		if (responseBody == null)
		{
			log.LogWarning(
				$"{nameof(GetAccessTokenFromEpicGamesAsync)} >> Error deserializing Epic Game Refresh Token response");
			throw new InvalidOperationException("Error deserializing Epic Game Refresh Token response"); // TODO : i18n
		}

		return responseBody;
	}

	public async Task<EpicTokenInfo> GetAccessTokenInfoAsync(string userId)
	{
		var storefrontConnection =
			await storefrontConnectionService.GetByUserAndStorefrontId(userId, Storefronts.EpicGamesStore);

		if (storefrontConnection == null)
			throw new UnauthorizedAccessException("The user is not logged into Epic Games"); // TODO : i18n

		if (storefrontConnection.TokenExpiresAt >= DateTime.UtcNow)
		{
			return await VerifyAccessTokenAsync(storefrontConnection.Token);
		}

		if (storefrontConnection.RefreshToken != null && storefrontConnection.RefreshTokenExpiresAt <= DateTime.UtcNow)
		{
			var refreshResponse = await RefreshFromEpicGamesAsync(storefrontConnection.RefreshToken);

			storefrontConnection.Token = refreshResponse.AccessToken;
			storefrontConnection.RefreshToken = refreshResponse.RefreshToken;
			storefrontConnection.TokenExpiresAt = DateTime.UtcNow.AddSeconds(refreshResponse.ExpiresIn);
			storefrontConnection.RefreshTokenExpiresAt = DateTime.UtcNow.AddSeconds(refreshResponse.RefreshExpires);
			storefrontConnection.ExternalAccountId = refreshResponse.AccountId;

			await storefrontConnectionService.UpdateAsync(storefrontConnection.Id, storefrontConnection);
		}

		return await VerifyAccessTokenAsync(storefrontConnection.Token);
	}

	private async Task<EpicTokenInfo> VerifyAccessTokenAsync(string accessToken)
	{
		var urlBuilder = new UriBuilder
		{
			Scheme = "https",
			Host = OauthHost,
			Path = "account/api/oauth/verify",
		};

		var httpClient = new HttpClient();
		httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {accessToken}");

		var response = await httpClient.GetAsync(urlBuilder.ToString());
		response.EnsureSuccessStatusCode();

		var responseBody = await response.Content.ReadFromJsonAsync<EpicTokenInfo>();

		if (responseBody == null)
			throw new InvalidOperationException("Error deserializing Epic Game Verification response"); // TODO : i18n

		return responseBody!;
	}

	private AuthenticationHeaderValue GetBasicAuthHeader()
	{
		var basicAuthValue = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{ClientId}:{ClientSecret}"));

		return new AuthenticationHeaderValue("Basic", basicAuthValue);
	}
}