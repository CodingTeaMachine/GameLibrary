using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.Steam.Models.SteamAPI;

public class SteamResponse<T>
{
	[JsonPropertyName("response")]
	public required T Response { get; init; }
}