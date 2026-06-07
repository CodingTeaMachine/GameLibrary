// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("collection_memberships")]
public sealed class CollectionMembership : BaseIgdbEntity
{
	[JsonPropertyName("game")]
	public Game? Game { get; set; }

	[JsonPropertyName("collection")]
	public Collection? Collection { get; set; }

	[JsonPropertyName("type")]
	public CollectionMembershipType? Type { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}