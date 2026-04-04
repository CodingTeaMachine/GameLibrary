using API.Data.DataHandling;
using API.Data.DataHandling.Filter;
using API.Domain.User.OwnedGames.Models;

namespace API.Domain.User.OwnedGames.Services;

public interface IUserOwnedGameOnStorefrontService
{
	public Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId, SortOptions sort, FilterOptions[] filters);
	Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId);
	
	public Task SaveToCurrentUserAsync(IEnumerable<string> storefrontGameIdList, long storefrontId);
}