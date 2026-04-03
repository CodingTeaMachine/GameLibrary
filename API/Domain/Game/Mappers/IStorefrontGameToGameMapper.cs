using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Mappers;

public interface IStorefrontGameToGameMapper<in TStorefrontGame>
{
	Models.Game Map(TStorefrontGame game);
	IEnumerable<Models.Game> MapList(IEnumerable<TStorefrontGame> games);
}