using API.Domain.Game.Models.Sync;
using API.Domain.Game.Subdomain.GameSource.Models;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Mappers;

public static class SteamGameToGameMapper
{
	public static OutsideGameMapResult Map(SteamGameDto steamGameDto)
	{
		var game =  new Game.Models.Game
		{
			Name = steamGameDto.Name!,
			GameSource = new GameSource
			{
				SourceType = GameSourceType.StorefrontSync,
				StorefrontId = Storefronts.Steam,
			}
		};
		
		return new OutsideGameMapResult(game, steamGameDto.AppId.ToString());
	}
	
	public static IEnumerable<OutsideGameMapResult> MapMany(IEnumerable<SteamGameDto> steamGamesDto) => steamGamesDto.Select(Map);
}