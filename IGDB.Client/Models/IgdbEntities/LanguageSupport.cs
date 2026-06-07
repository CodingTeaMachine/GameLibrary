// Auto-generated from IGDB.Client proto file. Do not edit manually.

using System.Text.Json.Serialization;
using Common.JsonConverters;
using IGDB.Client.Attributes;

namespace IGDB.Client.Models.IgdbEntities;

[IgdbEndpoint("language_supports")]
public sealed class LanguageSupport : BaseIgdbEntity
{
	[JsonPropertyName("game")]
	public Game? Game { get; set; }

	[JsonPropertyName("language")]
	public Language? Language { get; set; }

	[JsonPropertyName("language_support_type")]
	public LanguageSupportType? LanguageSupportType { get; set; }

	[JsonPropertyName("updated_at")]
	[JsonConverter(typeof(UnixTimestampConverter))]
	public DateTimeOffset? UpdatedAt { get; set; }
}