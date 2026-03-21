// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("artworks")]
public sealed class Artwork : BaseIgdbImageEntity
{
    [JsonPropertyName("artwork_type")]
    public ArtworkType? ArtworkType { get; set; }
}