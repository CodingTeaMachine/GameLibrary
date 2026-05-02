using DbCommon.BaseModels;

namespace API.Domain.Genre.Models;

public record GenreOutputDto : BaseIgdbEntityDto
{
	public string? Name { get; set; }

	public string? Slug { get; set; }
}