// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_time_to_beats")]
public sealed class GameTimeToBeat : BaseIgdbEntity
{
    [JsonPropertyName("game_id")]
    public int? GameId { get; set; }

    [JsonPropertyName("hastily")]
    public int? Hastily { get; set; }

    [JsonPropertyName("normally")]
    public int? Normally { get; set; }

    [JsonPropertyName("completely")]
    public int? Completely { get; set; }

    [JsonPropertyName("count")]
    public int? Count { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}