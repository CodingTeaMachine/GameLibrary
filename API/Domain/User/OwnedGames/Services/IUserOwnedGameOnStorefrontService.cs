using API.Data.DataHandling.SortAndFilter;
using API.Domain.User.OwnedGames.Models;

namespace API.Domain.User.OwnedGames.Services;

public interface IUserOwnedGameOnStorefrontService
{
	public Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId,
		QueryableEntityInput queryInput);

	public Task SaveToCurrentUserAsync(IEnumerable<string> storefrontGameIdList, long storefrontId);
}