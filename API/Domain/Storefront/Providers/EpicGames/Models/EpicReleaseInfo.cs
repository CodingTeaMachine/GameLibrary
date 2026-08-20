using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicReleaseInfo
{
	[JsonPropertyName("id")]
	public required string Id { get; init; }

	[JsonPropertyName("appId")]
	public required string AppId { get; init; }

	[JsonPropertyName("platforms")]
	public List<EpicPlatform> Platforms { get; init; } = [];

	[JsonPropertyName("dateAdded")]
	public DateTime DateAdded { get; init; }
}