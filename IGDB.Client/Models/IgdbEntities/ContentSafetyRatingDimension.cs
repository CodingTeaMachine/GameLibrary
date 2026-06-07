// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("content_safety_rating_dimensions")]
public sealed class ContentSafetyRatingDimension : BaseIgdbEntity
{
	[JsonPropertyName("content_safety_rating")]
	public ContentSafetyRating? ContentSafetyRating { get; set; }

	[JsonPropertyName("value")]
	public int? Value { get; set; }

	[JsonPropertyName("description")]
	public string? Description { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}