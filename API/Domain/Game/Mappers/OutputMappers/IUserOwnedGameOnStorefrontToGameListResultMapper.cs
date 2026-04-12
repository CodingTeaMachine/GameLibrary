using API.Domain.Game.Models.Outputs;
using API.Domain.User.OwnedGames.Models;

namespace API.Domain.Game.Mappers.OutputMappers;

public interface IUserOwnedGameOnStorefrontToGameListResultMapper
{
	IEnumerable<GameListResult> MapList(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts);
}