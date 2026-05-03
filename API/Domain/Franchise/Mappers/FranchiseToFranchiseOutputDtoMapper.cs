using API.Domain.Franchise.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Franchise.Mappers;

[Mapper]
public partial class FranchiseToFranchiseOutputDtoMapper
{
	[MapperIgnoreSource(nameof(Models.Franchise.Games))]
	[MapperIgnoreSource(nameof(Models.Franchise.IgdbId))]
	public partial FranchiseOutputDto ToDto(Models.Franchise input);
}