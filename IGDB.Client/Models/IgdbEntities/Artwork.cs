// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("artworks")]
public sealed class Artwork : BaseIgdbImageEntity
{
	[JsonPropertyName("artwork_type")]
	public ArtworkType? ArtworkType { get; set; }
}