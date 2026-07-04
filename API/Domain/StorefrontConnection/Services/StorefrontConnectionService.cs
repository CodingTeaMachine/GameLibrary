using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.StorefrontConnection.Services;

public class StorefrontConnectionService(
	GameLibraryDbContext context,
	ILogger<StorefrontConnectionService> logger
) : IStorefrontConnectionService
{
	public async Task CreateAsync(Models.StorefrontConnection storefrontConnection)
	{
		logger.LogInformation("Saving library provider login for user: {UserId}", storefrontConnection.UserId);
		var result = await context.StorefrontConnections.AddAsync(storefrontConnection);
		await context.SaveChangesAsync();
		logger.LogInformation("Saved library provider login for user: {UserId} with id: {CreatedProviderLogin}",
			storefrontConnection.UserId, result.Entity.Id);
	}

	public async Task UpdateAsync(long id, Models.StorefrontConnection storefrontConnection)
	{
		var entity = await context.StorefrontConnections.FindAsync(id);
		if (entity == null)
			throw new InvalidOperationException($"Storefront connection with id: {id} not found");

		entity.Token = storefrontConnection.Token;
		entity.RefreshToken = storefrontConnection.RefreshToken;
		entity.TokenExpiresAt = storefrontConnection.TokenExpiresAt;
		entity.RefreshTokenExpiresAt = storefrontConnection.RefreshTokenExpiresAt;

		context.StorefrontConnections.Update(entity);

		await context.SaveChangesAsync();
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