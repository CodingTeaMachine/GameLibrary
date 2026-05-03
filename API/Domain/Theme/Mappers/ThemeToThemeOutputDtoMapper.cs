using API.Domain.Theme.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Theme.Mappers;

[Mapper]
public partial class ThemeToThemeOutputDtoMapper
{
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.Url))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.Checksum))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.CreatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.UpdatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.Slug))]
	public partial ThemeOutputDto ToDto(IGDB.Models.IgdbEntities.Theme input);
}