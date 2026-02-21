// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_version_features")]
public sealed class GameVersionFeature : BaseIgdbEntity
{
    [JsonPropertyName("category")]
    public GameVersionFeatureCategoryEnum? Category { get; set; }

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("position")]
    public int? Position { get; set; }

    [JsonPropertyName("title")]
    public string? Title { get; set; }

    [JsonPropertyName("values")]
    public List<GameVersionFeatureValue>? Values { get; set; }
}