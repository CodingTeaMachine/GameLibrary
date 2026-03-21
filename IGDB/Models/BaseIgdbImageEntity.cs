using System.Text.Json.Serialization;
using IGDB.Models.IgdbEntities;

namespace IGDB.Models;

public class BaseIgdbImageEntity : BaseIgdbEntity
{
	[JsonPropertyName("alpha_channel")]
	public bool? AlphaChannel { get; set; }

	[JsonPropertyName("animated")]
	public bool? Animated { get; set; }

	[JsonPropertyName("height")]
	public int? Height { get; set; }

	[JsonPropertyName("image_id")]
	public string? ImageId { get; set; }

	[JsonPropertyName("url")]
	public string? Url { get; set; }

	[JsonPropertyName("width")]
	public int? Width { get; set; }

}