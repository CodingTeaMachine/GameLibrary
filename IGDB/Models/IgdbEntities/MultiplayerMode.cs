// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("multiplayer_modes")]
public sealed class MultiplayerMode : BaseIgdbEntity
{
    [JsonPropertyName("campaigncoop")]
    public bool? Campaigncoop { get; set; }

    [JsonPropertyName("dropin")]
    public bool? Dropin { get; set; }

    [JsonPropertyName("game")]
    public Game? Game { get; set; }

    [JsonPropertyName("lancoop")]
    public bool? Lancoop { get; set; }

    [JsonPropertyName("offlinecoop")]
    public bool? Offlinecoop { get; set; }

    [JsonPropertyName("offlinecoopmax")]
    public int? Offlinecoopmax { get; set; }

    [JsonPropertyName("offlinemax")]
    public int? Offlinemax { get; set; }

    [JsonPropertyName("onlinecoop")]
    public bool? Onlinecoop { get; set; }

    [JsonPropertyName("onlinecoopmax")]
    public int? Onlinecoopmax { get; set; }

    [JsonPropertyName("onlinemax")]
    public int? Onlinemax { get; set; }

    [JsonPropertyName("platform")]
    public Platform? Platform { get; set; }

    [JsonPropertyName("splitscreen")]
    public bool? Splitscreen { get; set; }

    [JsonPropertyName("splitscreenonline")]
    public bool? Splitscreenonline { get; set; }
}