namespace API.Domain.Company.Filters;

public interface IAlreadySyncedCompanyFilter
{
	public Task<List<IGDB.Models.IgdbEntities.Company>> Filler(
		List<IGDB.Models.IgdbEntities.Company> igdbCompanies);
}