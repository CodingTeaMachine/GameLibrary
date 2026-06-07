// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("age_ratings")]
public sealed class AgeRating : BaseIgdbEntity
{
	[JsonPropertyName("rating_cover_url")]
	public string? RatingCoverUrl { get; set; }

	[JsonPropertyName("synopsis")]
	public string? Synopsis { get; set; }

	[JsonPropertyName("organization")]
	public AgeRatingOrganization? Organization { get; set; }

	[JsonPropertyName("rating_category")]
	public AgeRatingCategory? RatingCategory { get; set; }

	[JsonPropertyName("rating_content_descriptions")]
	public List<AgeRatingContentDescriptionV2>? RatingContentDescriptions { get; set; }
}