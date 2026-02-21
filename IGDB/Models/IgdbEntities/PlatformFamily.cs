// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("platform_families")]
public sealed class PlatformFamily : BaseIgdbEntity
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }
}