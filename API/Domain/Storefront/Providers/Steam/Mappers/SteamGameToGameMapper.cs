using API.Domain.Game.Mappers;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using API.Domain.Storefront.Providers.Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.Steam.Mappers;

public sealed class SteamGameToGameMapper : IStorefrontGameToGameMapper<SteamGameDto>
{
	public Game.Models.Game Map(SteamGameDto steamGameDto)
	{
		return new Game.Models.Game
		{
			Name = steamGameDto.Name!,
			CoverId = steamGameDto.AppId.ToString(),
			GameSource = new GameSource
			{
				SourceType = GameSourceType.StorefrontSync,
				StorefrontId = Storefronts.Steam,
			},
			GameOnStorefronts = [new GameOnStorefront
			{
				StorefrontId = Storefronts.Steam,
				StorefrontGameId = steamGameDto.AppId.ToString()
			}]
		};
	}
	
	public IEnumerable<Game.Models.Game> MapList(IEnumerable<SteamGameDto> steamGamesDto) => steamGamesDto.Select(Map);
}