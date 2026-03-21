using API.Data;
using API.Domain.Storefront;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.Session.Services;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.OwnedGames.Services;

public class UserOwnedGameOnStorefrontService(
	GameLibraryDbContext dbContext,
	ISessionService sessionService
	) : IUserOwnedGameOnStorefrontService
{

	public async Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId)
	{
		return await dbContext.UserOwnedGamesOnStorefronts
			.Where(ugos => ugos.UserId == userId)
			.Where(ugos => storefrontId == Storefronts.All || ugos.StorefrontId == storefrontId)
			.Include(ugos => ugos.Game)
			.ToListAsync();
	}

	public async Task SaveToCurrentUserAsync(IEnumerable<Game.Models.Game> savedGames, long storefrontId)
	{
		ApplicationUser.Models.ApplicationUser currentUser = (await sessionService.GetCurrentUserAsync())!;
		var savedGameArray = savedGames as Game.Models.Game[] ?? savedGames.ToArray();
		var savedGameIds = savedGameArray.Select(sg => sg.Id);
		
		var gameIdsNotYetSavedToUser = await FilterGamesSavedToUserAsync(savedGameIds, currentUser.Id, storefrontId);
		var gamesNotYetSavedToUser = savedGameArray.Where(sg => gameIdsNotYetSavedToUser.Contains(sg.Id));

		IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefront = gamesNotYetSavedToUser.Select(sg => new UserOwnedGameOnStorefront
		{
			UserId = currentUser.Id,
			GameId = sg.Id,
			StorefrontId = storefrontId
		});
		
		await CreateManyAsync(userOwnedGameOnStorefront);
	}
	
	private async Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts)
	{
		await dbContext.UserOwnedGamesOnStorefronts.AddRangeAsync(userOwnedGameOnStorefronts);
		await dbContext.SaveChangesAsync();
	}
	
	private async Task<IEnumerable<long>> FilterGamesSavedToUserAsync(IEnumerable<long> gameIds, string userId, long storefrontId)
	{
		var gamesOwnedByUser = await ListByUserIdAsync(userId, storefrontId);
		
		return gameIds.Except(gamesOwnedByUser.Select(ugos => ugos.GameId));
	}


	
}