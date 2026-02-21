// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("age_rating_content_description_v2s")]
public sealed class AgeRatingContentDescriptionV2 : BaseIgdbEntity
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("organization")]
    public AgeRatingOrganization? Organization { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("description_type")]
    public AgeRatingContentDescriptionType? DescriptionType { get; set; }
}