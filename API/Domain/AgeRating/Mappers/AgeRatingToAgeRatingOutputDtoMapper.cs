using API.Domain.AgeRating.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.AgeRating.Mappers;

[Mapper]
public partial class AgeRatingToAgeRatingOutputDtoMapper()
{
	[MapperIgnoreSource(nameof(Models.AgeRating.GameId))]
	[MapperIgnoreSource(nameof(Models.AgeRating.Game))]
	[MapperIgnoreSource(nameof(Models.AgeRating.IgdbId))]
	[MapperIgnoreSource(nameof(Models.AgeRating.AgeRatingCategoryId))]
	[MapperIgnoreSource(nameof(Models.AgeRating.AgeRatingOrganizationId))]
	[MapperIgnoreSource(nameof(Models.AgeRating.DescriptionIds))]
	public partial AgeRatingOutputDto ToDto(Models.AgeRating input);

	public partial IEnumerable<AgeRatingOutputDto> ToDtoList(IEnumerable<Models.AgeRating> input);
}