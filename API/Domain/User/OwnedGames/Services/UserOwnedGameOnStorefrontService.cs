using API.Data;
using API.Domain.User.OwnedGames.Models;
using DbCommon.Repositories;

namespace API.Domain.User.OwnedGames.Services;

public class UserOwnedGameOnStorefrontService(
	GenericRepository<UserOwnedGameOnStorefront, GameLibraryDbContext> userOwnedGameOnStorefrontRepository
	) : IUserOwnedGameOnStorefrontService
{
	public async Task CreateManyAsync(IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefronts)
	{
		await userOwnedGameOnStorefrontRepository.InsertManyAsync(userOwnedGameOnStorefronts);
		await userOwnedGameOnStorefrontRepository.SaveChangesAsync();
	}

	public async Task<IEnumerable<UserOwnedGameOnStorefront>> ListByUserIdAsync(string userId, int storefrontId)
	{
		return await userOwnedGameOnStorefrontRepository
			.ListAsync(filter: ugos => ugos.UserId == userId && ugos.StorefrontId == storefrontId);
	}
}