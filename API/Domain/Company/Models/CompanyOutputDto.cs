using API.Domain.CompanyWebsite.Models;
using DbCommon.BaseModels;

namespace API.Domain.Company.Models;

public record CompanyOutputDto : BaseDbEntityDto
{
	public required string Name { get; set; }
	public required string Slug { get; set; }
	public List<CompanyWebsiteOutputDto> Websites { get; set; } = [];
}