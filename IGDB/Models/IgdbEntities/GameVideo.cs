// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_videos")]
public sealed class GameVideo : BaseIgdbEntity
{
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("video_id")]
    public string? VideoId { get; set; }
}