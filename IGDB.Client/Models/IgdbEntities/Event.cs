// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("events")]
public sealed class Event : BaseIgdbEntity
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }

	[JsonPropertyName("slug")]
	public string? Slug { get; set; }

	[JsonPropertyName("event_logo")]
	public EventLogo? EventLogo { get; set; }

	[JsonPropertyName("start_time")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? StartTime { get; set; }

	[JsonPropertyName("time_zone")]
	public string? TimeZone { get; set; }

	[JsonPropertyName("end_time")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? EndTime { get; set; }

	[JsonPropertyName("live_stream_url")]
	public string? LiveStreamUrl { get; set; }

	[JsonPropertyName("games")]
	public List<Game>? Games { get; set; }

	[JsonPropertyName("videos")]
	public List<GameVideo>? Videos { get; set; }

	[JsonPropertyName("event_networks")]
	public List<EventNetwork>? EventNetworks { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}