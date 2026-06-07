using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Company.Filters;

public class AlreadySyncedCompanyFilter(GameLibraryDbContext dbContext) : IAlreadySyncedCompanyFilter
{
	public async Task<List<IGDB.Client.Models.IgdbEntities.Company>> Filler(
		List<IGDB.Client.Models.IgdbEntities.Company> igdbCompanies)
	{
		var igdbIds = igdbCompanies.Select(ic => ic!.Id).ToList();

		var existingIds = await dbContext.Companies
			.Where(x => igdbIds.Contains(x.IgdbId!.Value))
			.Select(x => x.IgdbId)
			.ToListAsync();

		return igdbCompanies.Where(x => !existingIds.Contains(x!.Id)).ToList();
	}
}