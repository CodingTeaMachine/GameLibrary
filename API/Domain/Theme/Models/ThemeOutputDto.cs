using DbCommon.BaseModels;

namespace API.Domain.Theme.Models;

public record ThemeOutputDto : BaseIgdbEntityDto
{
	public required string Name { get; set; }
}