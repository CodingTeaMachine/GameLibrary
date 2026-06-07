// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("age_rating_categories")]
public sealed class AgeRatingCategory : BaseIgdbEntity
{
	[JsonPropertyName("rating")]
	public string? Rating { get; set; }

	[JsonPropertyName("organization")]
	public AgeRatingOrganization? Organization { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}