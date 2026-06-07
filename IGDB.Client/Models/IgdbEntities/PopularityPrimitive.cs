// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("popularity_primitives")]
public sealed class PopularityPrimitive : BaseIgdbEntity
{
	[JsonPropertyName("game_id")]
	public int? GameId { get; set; }

	[JsonPropertyName("popularity_type")]
	public PopularityType? PopularityType { get; set; }

	[JsonPropertyName("value")]
	public double? Value { get; set; }

	[JsonPropertyName("calculated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? CalculatedAt { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }

	[JsonPropertyName("external_popularity_source")]
	public ExternalGameSource? ExternalPopularitySource { get; set; }
}