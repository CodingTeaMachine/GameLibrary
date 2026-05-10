using API.Domain.GameWebsite.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.GameWebsite.Mappers;

[Mapper]
public partial class GameWebsiteToGameWebsiteOutputDtoMapper
{
	[MapperIgnoreSource(nameof(Models.GameWebsite.TypeId))]
	[MapperIgnoreSource(nameof(Models.GameWebsite.IgdbId))]
	[MapperIgnoreSource(nameof(Models.GameWebsite.GameId))]
	[MapperIgnoreSource(nameof(Models.GameWebsite.Game))]
	public partial GameWebsiteOutputDto ToDto(Models.GameWebsite input);

	public partial List<GameWebsiteOutputDto> ToDtoList(List<Models.GameWebsite> input);
}