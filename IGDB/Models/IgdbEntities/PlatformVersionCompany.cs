// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("platform_version_companies")]
public sealed class PlatformVersionCompany : BaseIgdbEntity
{
    [JsonPropertyName("comment")]
    public string? Comment { get; set; }

    [JsonPropertyName("company")]
    public Company? Company { get; set; }

    [JsonPropertyName("developer")]
    public bool? Developer { get; set; }

    [JsonPropertyName("manufacturer")]
    public bool? Manufacturer { get; set; }
}