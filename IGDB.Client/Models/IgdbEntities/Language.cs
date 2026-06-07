// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("languages")]
public sealed class Language : BaseIgdbEntity
{
	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("native_name")]
	public string? NativeName { get; set; }

	[JsonPropertyName("locale")]
	public string? Locale { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}