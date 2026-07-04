using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicTokenInfo(
	[property: JsonPropertyName("token")] string Token,
	[property: JsonPropertyName("session_id")]
	string SessionId,
	[property: JsonPropertyName("token_type")]
	string TokenType,
	[property: JsonPropertyName("client_id")]
	string ClientId,
	[property: JsonPropertyName("internal_client")]
	bool InternalClient,
	[property: JsonPropertyName("client_service")]
	string ClientService,
	[property: JsonPropertyName("account_id")]
	string AccountId,
	[property: JsonPropertyName("expires_in")]
	int ExpiresIn,
	[property: JsonPropertyName("expires_at")]
	DateTimeOffset ExpiresAt,
	[property: JsonPropertyName("auth_method")]
	string AuthMethod,
	[property: JsonPropertyName("display_name")]
	string DisplayName,
	[property: JsonPropertyName("app")] string App,
	[property: JsonPropertyName("in_app_id")]
	string InAppId,
	[property: JsonPropertyName("device_id")]
	string DeviceId,
	[property: JsonPropertyName("scope")] IReadOnlyList<string> Scope,
	[property: JsonPropertyName("product_id")]
	string ProductId,
	[property: JsonPropertyName("application_id")]
	string ApplicationId,
	[property: JsonPropertyName("acr")] string Acr,
	[property: JsonPropertyName("auth_time")]
	DateTimeOffset AuthTime
);