using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Company.Services;

public class CompanyService(GameLibraryDbContext dbContext) : ICompanyService
{
	public async Task<List<Models.Company>> CreateManyAsync(List<Models.Company> companies)
	{
		await dbContext.Companies.AddRangeAsync(companies);
		await dbContext.SaveChangesAsync();
		return companies;
	}

	public async Task<List<Models.Company>> ListAsync(List<long> igdbCompanyIds)
	{
		return await dbContext.Companies
			.Where(x => x.IgdbId != null && igdbCompanyIds.Contains(x.IgdbId.Value))
			.ToListAsync();
	}
}