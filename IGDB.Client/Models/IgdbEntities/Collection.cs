// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("collections")]
public sealed class Collection : BaseIgdbEntity
{
	[JsonPropertyName("games")]
	public List<Game>? Games { get; set; }

	[JsonPropertyName("name")]
	public string? Name { get; set; }

	[JsonPropertyName("slug")]
	public string? Slug { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }

	[JsonPropertyName("type")]
	public CollectionType? Type { get; set; }

	[JsonPropertyName("as_parent_relations")]
	public List<CollectionRelation>? AsParentRelations { get; set; }

	[JsonPropertyName("as_child_relations")]
	public List<CollectionRelation>? AsChildRelations { get; set; }
}