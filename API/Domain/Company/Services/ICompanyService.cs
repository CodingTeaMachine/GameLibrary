namespace API.Domain.Company.Services;

public interface ICompanyService
{
	Task<List<Models.Company>> CreateManyAsync(List<Models.Company> companies);
	Task<List<Models.Company>> ListAsync(List<long> igdbCompanyIds);
}