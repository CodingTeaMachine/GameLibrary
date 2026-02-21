// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("game_content_safety_ratings")]
public sealed class GameContentSafetyRating : BaseIgdbEntity
{
    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("content_safety_rating_dimension")]
    public ContentSafetyRatingDimension? ContentSafetyRatingDimension { get; set; }

    [JsonPropertyName("content_safety_rating")]
    public ContentSafetyRating? ContentSafetyRating { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}