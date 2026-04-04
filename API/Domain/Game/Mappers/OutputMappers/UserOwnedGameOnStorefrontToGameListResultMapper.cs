using API.Domain.Game.Models.Outputs;
using API.Domain.User.OwnedGames.Models;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

namespace API.Domain.Game.Mappers.OutputMappers;

public class UserOwnedGameOnStorefrontToGameListResultMapper(IServer server)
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
					CoverUrl: first.Game.CoverId != null ? GetImageUrl(server, first.Game.CoverId!) : null,
					StorefrontIdList: group.Select(ugos => ugos.StorefrontId).ToList()
				);
			});
	}

	private static string GetImageUrl(IServer server, string imageId)
	{
		var addresses = server.Features.Get<IServerAddressesFeature>();
		var baseUrl = addresses?.Addresses.FirstOrDefault();

		return $"{baseUrl}/api/games/image/cover/{imageId}";
	}
}