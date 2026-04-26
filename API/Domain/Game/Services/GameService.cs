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

	/// <summary>
	/// 
	/// </summary>
	/// <param name="id"></param>
	/// <returns></returns>
	/// <exception cref="KeyNotFoundException"></exception>
	public async Task<Models.Game> GetByIdAsync(long id)
	{
		return await dbContext.Games.FindAsync(id) ?? throw new KeyNotFoundException("Game not found."); // TODO: i18n
	}

	public async Task<Models.Game> GetByIdForViewAsync(long id)
	{
		return await dbContext.Games
			.Include(g => g.GameOnStorefronts)
			.FirstOrDefaultAsync(g => g.Id == id) ?? throw new KeyNotFoundException("Game not found."); // TODO: i18n
	}
}