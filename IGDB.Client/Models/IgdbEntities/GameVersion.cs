// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("game_versions")]
public sealed class GameVersion : BaseIgdbEntity
{
	[JsonPropertyName("features")]
	public List<GameVersionFeature>? Features { get; set; }

	[JsonPropertyName("game")]
	public Game? Game { get; set; }

	[JsonPropertyName("games")]
	public List<Game>? Games { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }
}