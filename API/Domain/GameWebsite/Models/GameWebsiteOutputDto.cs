using DbCommon.BaseModels;
using IGDB.Client.Models.IgdbEntities;

namespace API.Domain.GameWebsite.Models;

public record GameWebsiteOutputDto : BaseDbEntityDto
{
	public bool Trusted { get; set; }
	public required string Url { get; set; }
	public WebsiteType? Type { get; set; }
}