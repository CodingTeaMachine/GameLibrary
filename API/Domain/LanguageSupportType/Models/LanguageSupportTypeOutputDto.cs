using DbCommon.BaseModels;

namespace API.Domain.LanguageSupportType.Models;

public record LanguageSupportTypeOutputDto : BaseIgdbEntityDto
{
	public required string Name { get; set; }
}