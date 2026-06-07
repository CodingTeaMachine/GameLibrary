using API.Data.Converters;

namespace API.Domain.Franchise.Mappers;

public class IgdbFranchiseToFranchiseMapper : IMapper<IGDB.Client.Models.IgdbEntities.Franchise, Models.Franchise>
{
	public Models.Franchise Map(IGDB.Client.Models.IgdbEntities.Franchise input)
	{
		return new Models.Franchise()
		{
			IgdbId = input.Id,
			Name = input.Name!,
			Slug = input.Slug!,
		};
	}
}