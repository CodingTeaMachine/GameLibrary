using API.Domain.Theme.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Theme.Mappers;

[Mapper]
public partial class ThemeToThemeOutputDtoMapper
{
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.Url))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.Checksum))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.CreatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.UpdatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.Slug))]
	public partial ThemeOutputDto ToDto(IGDB.Client.Models.IgdbEntities.Theme input);
}