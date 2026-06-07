using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Franchise.Filters;

public class AlreadySyncedFranchiseFilter(GameLibraryDbContext dbContext) : IAlreadySyncedFranchiseFilter
{
	public async Task<List<IGDB.Client.Models.IgdbEntities.Franchise>> Filler(
		List<IGDB.Client.Models.IgdbEntities.Franchise> igdbFranchises)
	{
		var igdbIds = igdbFranchises.Select(ic => ic!.Id).ToList();

		var existingIds = await dbContext.Franchises
			.Where(x => igdbIds.Contains(x.IgdbId!.Value))
			.Select(x => x.IgdbId)
			.ToListAsync();

		return igdbFranchises.Where(x => !existingIds.Contains(x!.Id)).ToList();
	}
}