using System.Text.Json.Serialization;

namespace API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

public sealed class GetOwnedGamesOutput
{
	[JsonPropertyName("game_count")]
	public int GameCount { get; set; }

	[JsonPropertyName("games")]
	public List<SteamGameDto> Games { get; set; } = [];

}