// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("event_networks")]
public sealed class EventNetwork : BaseIgdbEntity
{
	[JsonPropertyName("event")]
	public Event? Event { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }

	[JsonPropertyName("network_type")]
	public NetworkType? NetworkType { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}