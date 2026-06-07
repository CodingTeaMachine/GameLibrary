// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("covers")]
public sealed class Cover : BaseIgdbImageEntity
{
	[JsonPropertyName("game_localization")]
	public GameLocalization? GameLocalization { get; set; }
}