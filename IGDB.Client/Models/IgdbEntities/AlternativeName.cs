// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("alternative_names")]
public sealed class AlternativeName : BaseIgdbEntity
{
	[JsonPropertyName("comment")]
	public string? Comment { get; set; }

	[JsonPropertyName("game")]
	public Game? Game { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }
}