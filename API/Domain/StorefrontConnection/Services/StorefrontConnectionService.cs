using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.StorefrontConnection.Services;

public class StorefrontConnectionService(
	GameLibraryDbContext context,
	ILogger<StorefrontConnectionService> logger
)
	: IStorefrontConnectionService
{
	public async Task CreateAsync(Models.StorefrontConnection storefrontConnection)
	{
		logger.LogInformation("Saving library provider login for user: {UserId}", storefrontConnection.UserId);
		var result = await context.StorefrontConnections.AddAsync(storefrontConnection);
		await context.SaveChangesAsync();
		logger.LogInformation("Saved library provider login for user: {UserId} with id: {CreatedProviderLogin}",
			storefrontConnection.UserId, result.Entity.Id);
	}

	public async Task<Models.StorefrontConnection?> GetByUserAndStorefrontId(string userId, long storefrontId)
	{
		return await context.StorefrontConnections.Where(sc => sc.UserId == userId && sc.StorefrontId == storefrontId)
			.FirstOrDefaultAsync();
	}

	public async Task<IEnumerable<Models.StorefrontConnection>> GetAllByUser(string userId)
	{
		return await context.StorefrontConnections.Where(sc => sc.UserId == userId).ToListAsync();
	}
}