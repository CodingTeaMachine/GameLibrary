namespace API.Domain.Franchise.Services;

public interface IFranchiseService
{
	Task<List<Models.Franchise>> CreateManyAsync(List<Models.Franchise> franchises);

	Task<List<Models.Franchise>> ListAsync(List<long> igdbFranchiseIds);
}