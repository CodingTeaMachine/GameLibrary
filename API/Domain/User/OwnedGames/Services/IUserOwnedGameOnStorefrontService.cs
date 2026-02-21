using API.Domain.User.OwnedGames.Models;

namespace API.Domain.User.OwnedGames.Services;

public interface IUserOwnedGameOnStorefrontService
{
	public Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts);
	
	public Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, int storefrontId);
}