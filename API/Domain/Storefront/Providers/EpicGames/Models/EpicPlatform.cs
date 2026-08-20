using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.EpicGames.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum EpicPlatform
{
	Windows,
	Win32,
	Mac,
	Linux,
	Android,
}