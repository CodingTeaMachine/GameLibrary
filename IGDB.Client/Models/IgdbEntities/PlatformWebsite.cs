// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("platform_websites")]
public sealed class PlatformWebsite : BaseIgdbEntity
{
	[JsonPropertyName("trusted")]
	public bool? Trusted { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }

	[JsonPropertyName("type")]
	public WebsiteType? Type { get; set; }
}