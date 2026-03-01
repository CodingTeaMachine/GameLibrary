using API.Data;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.Session.Services;
using DbCommon.Repositories;

namespace API.Domain.User.OwnedGames.Services;

public class UserOwnedGameOnStorefrontService(
	GenericRepository<UserOwnedGameOnStorefront, GameLibraryDbContext> userOwnedGameOnStorefrontRepository,
	ISessionService sessionService
	) : IUserOwnedGameOnStorefrontService
{
	public async Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts)
	{
		await userOwnedGameOnStorefrontRepository.InsertManyAsync(userOwnedGameOnStorefronts);
		await userOwnedGameOnStorefrontRepository.SaveChangesAsync();
	}

	public async Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId)
	{
		return await userOwnedGameOnStorefrontRepository
			.ListAsync(filter: ugos => ugos.UserId == userId && ugos.StorefrontId == storefrontId);
	}

	public async Task<IEnumerable<long>> FilterGamesSavedToUserAsync(IEnumerable<long> gameIds, string userId, long storefrontId)
	{
		var gamesOwnedByUser = await ListByUserIdAsync(userId, storefrontId);
		
		return gameIds.Except(gamesOwnedByUser.Select(ugos => ugos.GameId));
	}
	
	public async Task SaveToCurrentUserAsync(IEnumerable<Game.Models.Game> savedGames, long storefrontId)
	{

		ApplicationUser.Models.ApplicationUser currentUser = (await sessionService.GetCurrentUserAsync())!;

		IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefront = savedGames.Select(sg => new UserOwnedGameOnStorefront
		{
			UserId = currentUser.Id,
			GameId = sg.Id,
			StorefrontId = storefrontId
		});
		
		await CreateManyAsync(userOwnedGameOnStorefront);
	}
	
}