using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Mappers;

public static class SteamGameToGameMapper
{
	public static Game.Models.Game Map(SteamGameDto steamGameDto)
	{
		return new Game.Models.Game
		{
			Name = steamGameDto.Name!
		};
	}
	
	public static IEnumerable<Game.Models.Game> MapMany(IEnumerable<SteamGameDto> steamGamesDto) => steamGamesDto.Select(Map);
}