// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("platforms")]
public sealed class Platform : BaseIgdbEntity
{
    [JsonPropertyName("abbreviation")]
    public string? Abbreviation { get; set; }

    [JsonPropertyName("alternative_name")]
    public string? AlternativeName { get; set; }

    [JsonPropertyName("generation")]
    public int? Generation { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("platform_logo")]
    public PlatformLogo? PlatformLogo { get; set; }

    [JsonPropertyName("platform_family")]
    public PlatformFamily? PlatformFamily { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("versions")]
    public List<PlatformVersion>? Versions { get; set; }

    [JsonPropertyName("websites")]
    public List<PlatformWebsite>? Websites { get; set; }

    [JsonPropertyName("platform_type")]
    public PlatformType? PlatformType { get; set; }
}