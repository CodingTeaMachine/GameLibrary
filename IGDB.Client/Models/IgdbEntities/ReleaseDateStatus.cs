// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("release_date_statuses")]
public sealed class ReleaseDateStatus : BaseIgdbEntity
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}