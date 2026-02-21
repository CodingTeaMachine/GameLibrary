// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("platform_versions")]
public sealed class PlatformVersion : BaseIgdbEntity
{
    [JsonPropertyName("companies")]
    public List<PlatformVersionCompany>? Companies { get; set; }

    [JsonPropertyName("connectivity")]
    public string? Connectivity { get; set; }

    [JsonPropertyName("cpu")]
    public string? Cpu { get; set; }

    [JsonPropertyName("graphics")]
    public string? Graphics { get; set; }

    [JsonPropertyName("main_manufacturer")]
    public PlatformVersionCompany? MainManufacturer { get; set; }

    [JsonPropertyName("media")]
    public string? Media { get; set; }

    [JsonPropertyName("memory")]
    public string? Memory { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("os")]
    public string? Os { get; set; }

    [JsonPropertyName("output")]
    public string? Output { get; set; }

    [JsonPropertyName("platform_logo")]
    public PlatformLogo? PlatformLogo { get; set; }

    [JsonPropertyName("platform_version_release_dates")]
    public List<PlatformVersionReleaseDate>? PlatformVersionReleaseDates { get; set; }

    [JsonPropertyName("resolutions")]
    public string? Resolutions { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("sound")]
    public string? Sound { get; set; }

    [JsonPropertyName("storage")]
    public string? Storage { get; set; }

    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }
}