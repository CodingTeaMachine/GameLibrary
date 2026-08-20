using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

public record EpicGameKeyImage
{
	[JsonPropertyName("type")]
	public string Type { get; init; }

	[JsonPropertyName("url")]
	public required string Url { get; init; }

	[JsonPropertyName("md5")]
	public required string Md5 { get; init; }

	[JsonPropertyName("width")]
	public int Width { get; init; }

	[JsonPropertyName("height")]
	public int Height { get; init; }

	[JsonPropertyName("size")]
	public uint Size { get; set; }

	[JsonPropertyName("uploadedDate")]
	public DateTime UploadedDate { get; init; }
}