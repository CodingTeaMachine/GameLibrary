using System.Text.Json.Serialization;

namespace IGDB.Models.Auth;

public record LoginOutput
{
	[JsonPropertyName("access_token")]
	public required string AccessToken { get; init; }
	
	[JsonPropertyName("expires_in")]
	public long ExpiresIn { get; init; }
	
	[JsonPropertyName("token_type")]
	public required string TokenType { get; init; }
};