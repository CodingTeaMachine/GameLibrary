using API.Data;

namespace API.Domain.Game.Services;

public class GameService(GenericRepository<Models.Game> gameRepository) : IGameService
{

	public async Task<IEnumerable<Models.Game>> ListAsync()
	{
		return await gameRepository.ListAsync();
	}
}