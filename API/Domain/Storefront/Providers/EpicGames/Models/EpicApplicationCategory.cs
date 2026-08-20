using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public class EpicApplicationCategory
{
	[JsonPropertyName("path")]
	public required string Path { get; init; }
}