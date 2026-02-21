// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("popularity_types")]
public sealed class PopularityType : BaseIgdbEntity
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("external_popularity_source")]
    public ExternalGameSource? ExternalPopularitySource { get; set; }
}