namespace API.Domain.Franchise.Filters;

public interface IAlreadySyncedFranchiseFilter
{
	public Task<List<IGDB.Client.Models.IgdbEntities.Franchise>> Filler(
		List<IGDB.Client.Models.IgdbEntities.Franchise> igdbFranchises);
}