using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicAuthTokenResponse
{
	[JsonPropertyName("access_token")]
	public string AccessToken { get; init; } = string.Empty;

	[JsonPropertyName("expires_in")]
	public int ExpiresIn { get; init; }

	[JsonPropertyName("expires_at")]
	public DateTimeOffset ExpiresAt { get; init; }

	[JsonPropertyName("token_type")]
	public string TokenType { get; init; } = string.Empty;

	[JsonPropertyName("refresh_token")]
	public string RefreshToken { get; init; } = string.Empty;

	[JsonPropertyName("refresh_expires")]
	public int RefreshExpires { get; init; }

	[JsonPropertyName("refresh_expires_at")]
	public DateTimeOffset RefreshExpiresAt { get; init; }

	[JsonPropertyName("account_id")]
	public string AccountId { get; init; } = string.Empty;

	[JsonPropertyName("client_id")]
	public string ClientId { get; init; } = string.Empty;

	[JsonPropertyName("internal_client")]
	public bool InternalClient { get; init; }

	[JsonPropertyName("client_service")]
	public string ClientService { get; init; } = string.Empty;

	[JsonPropertyName("scope")]
	public List<string> Scope { get; init; } = [];

	[JsonPropertyName("displayName")]
	public string DisplayName { get; init; } = string.Empty;

	[JsonPropertyName("app")]
	public string App { get; init; } = string.Empty;

	[JsonPropertyName("in_app_id")]
	public string InAppId { get; init; } = string.Empty;

	[JsonPropertyName("device_id")]
	public string DeviceId { get; init; } = string.Empty;

	[JsonPropertyName("product_id")]
	public string ProductId { get; init; } = string.Empty;

	[JsonPropertyName("application_id")]
	public string ApplicationId { get; init; } = string.Empty;

	[JsonPropertyName("country")]
	public string Country { get; init; } = string.Empty;

	[JsonPropertyName("platform")]
	public string Platform { get; init; } = string.Empty;

	[JsonPropertyName("acr")]
	public string Acr { get; init; } = string.Empty;

	[JsonPropertyName("auth_time")]
	public DateTimeOffset AuthTime { get; init; }
}