using DbCommon.BaseModels;
using IGDB.Models.IgdbEntities;

namespace API.Domain.CompanyWebsite.Models;

public record CompanyWebsiteOutputDto : BaseDbEntityDto
{
	public bool Trusted { get; set; }
	public required string Url { get; set; }
	public WebsiteType? Type { get; set; }
}