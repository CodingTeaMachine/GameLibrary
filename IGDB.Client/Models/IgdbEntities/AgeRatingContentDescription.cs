// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("age_rating_content_descriptions")]
public sealed class AgeRatingContentDescription : BaseIgdbEntity
{
	[JsonPropertyName("description")]
	public string? Description { get; set; }
}