using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

public sealed class SteamGameDto
{
	[JsonPropertyName("appid")]
	public long AppId { get; init; }
	
	[JsonPropertyName("name")]
	public string? Name { get; init; }
	
	[JsonPropertyName("playtime_2weeks")]
	public int? Playtime2Weeks { get; init; }
	
	[JsonPropertyName("playtime_forever")]
	public int? PlaytimeForever { get; init; }
	
	[JsonPropertyName("img_icon_url")]
	public string? ImgIconUrl { get; init; }
	
	[JsonPropertyName("img_logo_url")]
	public string? ImgLogoUrl { get; init; }
	
	[JsonPropertyName("has_community_visible_stats")]
	public bool? HasCommunityVisibleStats { get; init; }
}