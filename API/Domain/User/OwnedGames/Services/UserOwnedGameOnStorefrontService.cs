using API.Data;
using API.Data.DataHandling;
using API.Data.DataHandling.SortAndFilter;
using API.Domain.Storefront;
using API.Domain.User.OwnedGames.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.OwnedGames.Services;

public class UserOwnedGameOnStorefrontService(
	GameLibraryDbContext dbContext
) : IUserOwnedGameOnStorefrontService
{
	public async Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId,
		QueryableEntityInput queryInput)
	{
		return await dbContext.UserOwnedGamesOnStorefronts
			.Where(ugos => ugos.UserId == userId)
			.ApplyFilters(queryInput.Filters, UserOwnedGameOnStorefrontQueryOptions.Instance)
			.If(queryInput.Sort is not null,
				q => q.ApplySort(queryInput.Sort!, UserOwnedGameOnStorefrontQueryOptions.Instance))
			.Include(ugos => ugos.Game)
			.ToListAsync();
	}

	public async Task SaveToUserAsync(string userId, IEnumerable<long> gameIdList, long storefrontId)
	{
		var gameIdArray = gameIdList as long[] ?? gameIdList.ToArray();
		var gameIdsNotYetSavedToUser = await FilterGamesSavedToUserAsync(userId, gameIdArray, storefrontId);
		var gamesNotYetSavedToUser = gameIdArray.Where(gameIdsNotYetSavedToUser.Contains);

		var userOwnedGameOnStorefront = gamesNotYetSavedToUser.Select(savedGameId =>
			new UserOwnedGameOnStorefront
			{
				UserId = userId,
				GameId = savedGameId,
				StorefrontId = storefrontId
			});

		await CreateManyAsync(userOwnedGameOnStorefront);
	}

	public async Task<List<UserOwnedGameOnStorefront>> ListByUserIdAndGameIdAsync(string userId, long gameId)
	{
		return await dbContext.UserOwnedGamesOnStorefronts
			.Where(ugos => ugos.UserId == userId && ugos.GameId == gameId)
			.ToListAsync();
	}

	private async Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts)
	{
		await dbContext.UserOwnedGamesOnStorefronts.AddRangeAsync(userOwnedGameOnStorefronts);
		await dbContext.SaveChangesAsync();
	}

	private async Task<IEnumerable<long>> FilterGamesSavedToUserAsync(string userId, IEnumerable<long> gameIds,
		long storefrontId)
	{
		var gamesOwnedByUser = await ListByUserIdAsync(userId, storefrontId);

		return gameIds.Except(gamesOwnedByUser.Select(ugos => ugos.GameId));
	}

	private async Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId)
	{
		return await dbContext.UserOwnedGamesOnStorefronts
			.Where(ugos => ugos.UserId == userId)
			.If(storefrontId != Storefronts.All, q => q.Where(ugos => ugos.StorefrontId == storefrontId))
			.Include(ugos => ugos.Game)
			.ToListAsync();
	}
}