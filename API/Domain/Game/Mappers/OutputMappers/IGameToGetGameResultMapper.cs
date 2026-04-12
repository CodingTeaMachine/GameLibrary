using API.Domain.Game.Models.Outputs;

namespace API.Domain.Game.Mappers.OutputMappers;

public interface IGameToGetGameResultMapper
{
	GetGameResult Map(Models.Game game);
}