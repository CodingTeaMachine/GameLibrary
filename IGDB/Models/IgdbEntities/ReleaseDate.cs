// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("release_dates")]
public sealed class ReleaseDate : BaseIgdbEntity
{
    [JsonPropertyName("date")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? Date { get; set; }

    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("human")]
    public string? Human { get; set; }

    [JsonPropertyName("m")]
    public int? M { get; set; }

    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("y")]
    public int? Y { get; set; }

    [JsonPropertyName("status")]
    public ReleaseDateStatus? Status { get; set; }

    [JsonPropertyName("date_format")]
    public DateFormat? DateFormat { get; set; }

    [JsonPropertyName("release_region")]
    public ReleaseDateRegion? ReleaseRegion { get; set; }

    [JsonPropertyName("d")]
    public int? D { get; set; }
}