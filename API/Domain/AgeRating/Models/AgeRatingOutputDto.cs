using DbCommon.BaseModels;
using IGDB.Client.Models.IgdbEntities;

namespace API.Domain.AgeRating.Models;

public record AgeRatingOutputDto : BaseDbEntityDto
{
	public string? Synopsis { get; set; }

	public AgeRatingCategory? Category { get; set; }

	public AgeRatingOrganization? Organization { get; set; }

	public List<AgeRatingContentDescriptionV2> Descriptions { get; set; } = [];
}