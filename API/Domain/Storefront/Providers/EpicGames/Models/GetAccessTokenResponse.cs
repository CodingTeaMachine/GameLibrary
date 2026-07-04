using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicAuthTokenResponse(
	[property: JsonPropertyName("scope")] string Scope,
	[property: JsonPropertyName("token_type")]
	string TokenType,
	[property: JsonPropertyName("access_token")]
	string AccessToken,
	[property: JsonPropertyName("refresh_token")]
	string RefreshToken,
	[property: JsonPropertyName("expires_in")]
	int ExpiresIn,
	[property: JsonPropertyName("expires_at")]
	DateTime ExpiresAt,
	[property: JsonPropertyName("refresh_expires_in")]
	int RefreshExpiresIn,
	[property: JsonPropertyName("refresh_expires_at")]
	DateTimeOffset RefreshExpiresAt,
	[property: JsonPropertyName("account_id")]
	string AccountId,
	[property: JsonPropertyName("client_id")]
	string ClientId,
	[property: JsonPropertyName("application_id")]
	string ApplicationId
);