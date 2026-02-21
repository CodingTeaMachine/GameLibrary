// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("external_games")]
public sealed class ExternalGame : BaseIgdbEntity
{
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("uid")]
    public string? Uid { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("year")]
    public int? Year { get; set; }

    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    [JsonPropertyName("countries")]
    public List<int>? Countries { get; set; }

    [JsonPropertyName("external_game_source")]
    public ExternalGameSource? ExternalGameSource { get; set; }

    [JsonPropertyName("game_release_format")]
    public GameReleaseFormat? GameReleaseFormat { get; set; }
}