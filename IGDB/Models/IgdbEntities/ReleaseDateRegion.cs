// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("release_date_regions")]
public sealed class ReleaseDateRegion : BaseIgdbEntity
{
    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}