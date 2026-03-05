using API.Data;
using Microsoft.EntityFrameworkCore;


namespace API.Domain.Game.Services;

public class GameService(GameLibraryDbContext dbContext) : IGameService
{
	public async Task<IEnumerable<Models.Game>> ListAsync()
	{
		return await dbContext.Games.ToListAsync();
	}

	public async Task<IEnumerable<Models.Game>> CreateManyAsync(IEnumerable<Models.Game> games)
	{
		var gamesArray = games as Models.Game[] ?? games.ToArray();
		
		await dbContext.Games.AddRangeAsync(gamesArray);
		await dbContext.SaveChangesAsync();
		
		return gamesArray;
	}
}