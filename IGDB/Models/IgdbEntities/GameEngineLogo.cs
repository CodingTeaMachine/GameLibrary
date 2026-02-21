// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_engine_logos")]
public sealed class GameEngineLogo : BaseIgdbEntity
{
    [JsonPropertyName("alpha_channel")]
    public bool? AlphaChannel { get; set; }

    [JsonPropertyName("animated")]
    public bool? Animated { get; set; }

    [JsonPropertyName("height")]
    public int? Height { get; set; }

    [JsonPropertyName("image_id")]
    public string? ImageId { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("width")]
    public int? Width { get; set; }
}