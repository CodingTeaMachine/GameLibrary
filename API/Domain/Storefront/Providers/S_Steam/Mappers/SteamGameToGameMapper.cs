using API.Domain.Game.Models.Sync;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Mappers;

public static class SteamGameToGameMapper
{
	public static OutsideGameMapResult Map(SteamGameDto steamGameDto)
	{
		var game =  new Game.Models.Game
		{
			Name = steamGameDto.Name!
		};
		
		return new OutsideGameMapResult(game, steamGameDto.AppId.ToString());
	}
	
	public static IEnumerable<OutsideGameMapResult> MapMany(IEnumerable<SteamGameDto> steamGamesDto) => steamGamesDto.Select(Map);
}