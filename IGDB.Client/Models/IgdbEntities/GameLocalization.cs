// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("game_localizations")]
public sealed class GameLocalization : BaseIgdbEntity
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("cover")]
	public Cover? Cover { get; set; }

	[JsonPropertyName("game")]
	public Game? Game { get; set; }

	[JsonPropertyName("region")]
	public Region? Region { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}