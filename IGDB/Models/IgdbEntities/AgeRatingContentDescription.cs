// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("age_rating_content_descriptions")]
public sealed class AgeRatingContentDescription : BaseIgdbEntity
{
    [JsonPropertyName("description")]
    public string? Description { get; set; }
}