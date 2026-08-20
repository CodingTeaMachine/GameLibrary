using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicLibraryResponseMetadata
{
	[JsonPropertyName("nextCursor")]
	public string? NextCursor { get; init; }

	[JsonPropertyName("stateToken")]
	public string? StateToken { get; init; }

	public bool HasNextCursor => !string.IsNullOrEmpty(NextCursor);
}