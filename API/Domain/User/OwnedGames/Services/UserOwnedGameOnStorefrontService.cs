using API.Data;
using API.Data.DataHandling;
using API.Data.DataHandling.SortAndFilter;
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

	public async Task SaveToCurrentUserAsync(IEnumerable<string> storefrontGameIdList, long storefrontId)
	{
		ApplicationUser.Models.ApplicationUser currentUser = (await sessionService.GetCurrentUserAsync())!;
		var savedGameIds = GetGameIdFromStorefrontGameId(storefrontGameIdList.ToList(), storefrontId);

		var gameIdsNotYetSavedToUser = await FilterGamesSavedToUserAsync(savedGameIds, currentUser.Id, storefrontId);
		var gamesNotYetSavedToUser = savedGameIds.Where(gameIdsNotYetSavedToUser.Contains);

		IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefront = gamesNotYetSavedToUser.Select(savedGameId =>
			new UserOwnedGameOnStorefront
			{
				UserId = currentUser.Id,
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

	private async Task<IEnumerable<long>> FilterGamesSavedToUserAsync(IEnumerable<long> gameIds, string userId,
		long storefrontId)
	{
		var gamesOwnedByUser = await ListByUserIdAsync(userId, storefrontId);

		return gameIds.Except(gamesOwnedByUser.Select(ugos => ugos.GameId));
	}

	private List<long> GetGameIdFromStorefrontGameId(List<string> storefrontGameIdList, long storefrontId)
	{
		return dbContext.Games
			.Where(g => g.GameOnStorefronts.Any(gos =>
				gos.StorefrontId == storefrontId && storefrontGameIdList.Contains(gos.StorefrontGameId)))
			.Select(g => g.Id)
			.ToList();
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