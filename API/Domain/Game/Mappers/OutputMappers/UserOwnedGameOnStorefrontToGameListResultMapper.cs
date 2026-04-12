using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Resolvers;
using API.Domain.User.OwnedGames.Models;

namespace API.Domain.Game.Mappers.OutputMappers;

public class UserOwnedGameOnStorefrontToGameListResultMapper(ICoverImageUrlResolver coverImageUrlResolver)
	: IUserOwnedGameOnStorefrontToGameListResultMapper
{
	public IEnumerable<GameListResult> MapList(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts)
	{
		return userOwnedGameOnStorefronts
			.GroupBy(ugos => ugos.GameId)
			.Select(group =>
			{
				var first = group.First();
				return new GameListResult(
					Id: first.GameId,
					Name: first.Game.Name,
					CoverUrl: coverImageUrlResolver.GetImageUrl(first.Game.CoverId),
					StorefrontIdList: group.Select(ugos => ugos.StorefrontId).ToList()
				);
			});
	}
}