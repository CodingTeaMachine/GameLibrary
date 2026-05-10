using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Game.Services;

public class GameViewService(GameLibraryDbContext dbContext) : IGameViewService
{
	public async Task<Models.Game> GetByIdAsync(long id)
	{
		Models.Game game = await dbContext.Games
			.Include(g => g.GameOnStorefronts)
			.Include(g => g.InvolvedCompanies)
			.ThenInclude(c => c.Company)
			.Include(g => g.Franchise)
			.Include(g => g.LanguageSupports)
			.Include(g => g.AgeRatings)
			.Include(g => g.Websites)
			.FirstOrDefaultAsync(g => g.Id == id) ?? throw new KeyNotFoundException("Game not found."); // TODO: i18n

		return game;
	}
}