using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicCustomAttribute
{
	[JsonPropertyName("type")]
	public required string Type { get; init; }

	[JsonPropertyName("value")]
	public required string Value { get; init; }
}