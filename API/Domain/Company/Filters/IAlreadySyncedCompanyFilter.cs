namespace API.Domain.Company.Filters;

public interface IAlreadySyncedCompanyFilter
{
	public Task<List<IGDB.Client.Models.IgdbEntities.Company>> Filler(
		List<IGDB.Client.Models.IgdbEntities.Company> igdbCompanies);
}