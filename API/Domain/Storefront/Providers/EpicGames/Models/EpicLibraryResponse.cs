using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicLibraryResponse
{
	[JsonPropertyName("records")]
	public List<EpicLibraryResponseItem> Records { get; init; } = [];

	[JsonPropertyName("responseMetadata")]
	public EpicLibraryResponseMetadata? ResponseMetadata { get; init; }
};