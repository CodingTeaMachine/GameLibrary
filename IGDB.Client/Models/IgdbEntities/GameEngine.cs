// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("game_engines")]
public sealed class GameEngine : BaseIgdbEntity
{
	[JsonPropertyName("companies")]
	public List<Company>? Companies { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }

	[JsonPropertyName("logo")]
	public GameEngineLogo? Logo { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("platforms")]
	public List<Platform>? Platforms { get; set; }

	[JsonPropertyName("slug")]
	public string? Slug { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }
}