namespace API.Domain.Company.Services;

public interface ICompanyService
{
	Task<List<Models.Company>> SaveManyAsync(List<Models.Company> companies);
	Task<List<Models.Company>> ListAsync(List<long> igdbCompanyIds);
}