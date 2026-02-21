// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("involved_companies")]
public sealed class InvolvedCompany : BaseIgdbEntity
{
    [JsonPropertyName("company")]
    public Company? Company { get; set; }

    [JsonPropertyName("developer")]
    public bool? Developer { get; set; }

    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("porting")]
    public bool? Porting { get; set; }

    [JsonPropertyName("publisher")]
    public bool? Publisher { get; set; }

    [JsonPropertyName("supporting")]
    public bool? Supporting { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}