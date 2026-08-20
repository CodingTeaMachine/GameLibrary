using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicLibraryResponseItem
{
	[JsonPropertyName("namespace")]
	public string? Namespace { get; init; }

	[JsonPropertyName("catalogItemId")]
	public string? CatalogItemId { get; init; }

	[JsonPropertyName("appName")]
	public string AppName { get; init; }

	[JsonPropertyName("country")]
	public string Country { get; init; }

	[JsonPropertyName("platform")]
	public List<string> Platform { get; init; } = [];

	[JsonPropertyName("productId")]
	public string ProductId { get; init; }

	[JsonPropertyName("sandboxName")]
	public string SandboxName { get; init; }

	[JsonPropertyName("sandboxType")]
	public string SandboxType { get; init; }

	[JsonPropertyName("recordType")]
	public string RecordType { get; init; }

	[JsonPropertyName("acquisitionDate")]
	public DateTime AcquisitionDate { get; init; }

	//There is a "dependencies" array in the response, but I've never seen the type of it...
}