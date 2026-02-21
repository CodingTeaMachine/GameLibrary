// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_version_feature_values")]
public sealed class GameVersionFeatureValue : BaseIgdbEntity
{
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("game_feature")]
    public GameVersionFeature? GameFeature { get; set; }

    [JsonPropertyName("included_feature")]
    public GameVersionFeatureValueIncludedFeatureEnum? IncludedFeature { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }
}