// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("platform_version_release_dates")]
public sealed class PlatformVersionReleaseDate : BaseIgdbEntity
{
	[JsonPropertyName("date")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? Date { get; set; }

	[JsonPropertyName("human")]
	public string? Human { get; set; }

	[JsonPropertyName("m")]
	public int? M { get; set; }

	[JsonPropertyName("platform_version")]
	public PlatformVersion? PlatformVersion { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }

	[JsonPropertyName("y")]
	public int? Y { get; set; }

	[JsonPropertyName("date_format")]
	public DateFormat? DateFormat { get; set; }

	[JsonPropertyName("release_region")]
	public ReleaseDateRegion? ReleaseRegion { get; set; }
}