// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("age_rating_categories")]
public sealed class AgeRatingCategory : BaseIgdbEntity
{
    [JsonPropertyName("rating")]
    public string? Rating { get; set; }

    [JsonPropertyName("organization")]
    public AgeRatingOrganization? Organization { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}