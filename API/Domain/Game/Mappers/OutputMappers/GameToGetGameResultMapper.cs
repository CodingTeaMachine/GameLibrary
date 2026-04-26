using API.Data.Converters;
using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Resolvers;

namespace API.Domain.Game.Mappers.OutputMappers;

public class GameToGetGameResultMapper(ICoverImageUrlResolver coverImageUrlResolver)
	: IMapper<Models.Game, GetGameResult>
{
	public GetGameResult Map(Models.Game game)
	{
		return new GetGameResult
		{
			Id = game.Id,
			Name = game.Name,
			CoverUrl = coverImageUrlResolver.GetImageUrl(game.CoverId),
			Summary = game.Summary,
			AvailableStorefrontIds = game.GameOnStorefronts.Select(gos => gos.StorefrontId).ToList(),
		};
	}
}