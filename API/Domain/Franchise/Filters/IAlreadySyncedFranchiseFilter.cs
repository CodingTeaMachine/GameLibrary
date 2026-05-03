namespace API.Domain.Franchise.Filters;

public interface IAlreadySyncedFranchiseFilter
{
	public Task<List<IGDB.Models.IgdbEntities.Franchise>> Filler(
		List<IGDB.Models.IgdbEntities.Franchise> igdbFranchises);
}