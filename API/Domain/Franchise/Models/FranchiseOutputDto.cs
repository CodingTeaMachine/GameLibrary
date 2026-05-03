using DbCommon.BaseModels;

namespace API.Domain.Franchise.Models;

public record FranchiseOutputDto : BaseDbEntityDto
{
	public required string Name { get; set; }
	public required string Slug { get; set; }
}