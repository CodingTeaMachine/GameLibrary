using API.Data;
using API.Domain.Game.Subdomain.LanguageSupport.Models;
using DbCommon.Repositories;
using IgdbExternalGame = IGDB.Models.IgdbEntities.ExternalGame;


namespace API.Domain.Game.Services;

public class GameService(GenericRepository<Models.Game, GameLibraryDbContext> gameRepository) : IGameService
{
	public async Task<IEnumerable<Models.Game>> ListAsync()
	{
		return await gameRepository.ListAsync();
	}

	public async Task<IEnumerable<Models.Game>> CreateManyAsync(IEnumerable<Models.Game> games)
	{
		var gamesArray = games as Models.Game[] ?? games.ToArray();
		
		await gameRepository.InsertManyAsync(gamesArray);
		await gameRepository.SaveChangesAsync();
		
		return gamesArray;
	}
}