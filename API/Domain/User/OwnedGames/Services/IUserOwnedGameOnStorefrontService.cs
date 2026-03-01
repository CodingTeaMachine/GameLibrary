using API.Domain.User.OwnedGames.Models;

namespace API.Domain.User.OwnedGames.Services;

public interface IUserOwnedGameOnStorefrontService
{
	public Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts);
	
	public Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, long storefrontId);
	
	public Task<IEnumerable<long>> FilterGamesSavedToUserAsync(IEnumerable<long> gameIds,  string userId, long storefrontId);

	public Task SaveToCurrentUserAsync(IEnumerable<Game.Models.Game> savedGames, long storefrontId);
}