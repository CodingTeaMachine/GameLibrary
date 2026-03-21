// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("covers")]
public sealed class Cover : BaseIgdbImageEntity
{
    [JsonPropertyName("game_localization")]
    public GameLocalization? GameLocalization { get; set; }
}