// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("collection_relations")]
public sealed class CollectionRelation : BaseIgdbEntity
{
    [JsonPropertyName("child_collection")]
    public Collection? ChildCollection { get; set; }

    [JsonPropertyName("parent_collection")]
    public Collection? ParentCollection { get; set; }

    [JsonPropertyName("type")]
    public CollectionRelationType? Type { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }
}