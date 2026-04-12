using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Resolvers;

namespace API.Domain.Game.Mappers.OutputMappers;

public class GameToGetGameResultMapper(ICoverImageUrlResolver coverImageUrlResolver) : IGameToGetGameResultMapper
{
	public GetGameResult Map(Models.Game game)
	{
		return new GetGameResult
		{
			Id = game.Id,
			Name = game.Name,
			CoverUrl = coverImageUrlResolver.GetImageUrl(game.CoverId)
		};
	}
}