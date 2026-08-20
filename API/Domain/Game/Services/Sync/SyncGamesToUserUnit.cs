using API.Data;
using API.Domain.User.OwnedGames.Services;
using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Services.Sync;

public class SyncGamesToUserUnit(
	GameLibraryDbContext dbContext,
	IGameService gameService,
	IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
	ILogger<SyncGamesToUserUnit> logger
) : ISyncGamesToUserUnit
{
	public async Task SaveGamesToUserAsync(string userId, IEnumerable<Models.Game> games,
		List<GameFromStorefrontIdentifier> gamesFromStorefront,
		long storefrontId)
	{
		await using var transaction = await dbContext.Database.BeginTransactionAsync();

		try
		{
			var savedGames = await gameService.CreateManyAsync(games);

			await userOwnedGameOnStorefrontService.SaveToUserAsync(userId, savedGames.Select(g => g.Id), storefrontId);

			await transaction.CommitAsync();
			logger.LogInformation("Done saving games and user owned games to database.");
		}
		catch (Exception e)
		{
			await transaction.RollbackAsync();
			logger.LogError(e, "Error saving games to database");
			throw;
		}
	}
}