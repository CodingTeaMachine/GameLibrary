using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Franchise.Services;

public class FranchiseService(GameLibraryDbContext dbContext) : IFranchiseService
{
	public async Task<List<Models.Franchise>> CreateManyAsync(List<Models.Franchise> franchises)
	{
		await dbContext.AddRangeAsync(franchises);
		await dbContext.SaveChangesAsync();
		return franchises;
	}

	public async Task<List<Models.Franchise>> ListAsync(List<long> igdbFranchiseIds)
	{
		return await dbContext.Franchises
			.Where(x => x.IgdbId != null && igdbFranchiseIds.Contains(x.IgdbId.Value))
			.ToListAsync();
	}
}