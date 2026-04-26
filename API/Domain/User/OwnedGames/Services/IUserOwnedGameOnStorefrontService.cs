using API.Data.DataHandling.SortAndFilter;
using API.Domain.User.OwnedGames.Models;

namespace API.Domain.User.OwnedGames.Services;

public interface IUserOwnedGameOnStorefrontService
{
	public Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId,
		QueryableEntityInput queryInput);

	public Task SaveToCurrentUserAsync(IEnumerable<string> storefrontGameIdList, long storefrontId);

	public Task<List<UserOwnedGameOnStorefront>> ListByUserIdAndGameIdAsync(string userId, long gameId);
}