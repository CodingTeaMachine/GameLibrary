using API.Domain.Genre.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Genre.Mappers;

[Mapper]
public partial class GenreToGenreOutputDtoMapper
{
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.Url))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.Checksum))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.CreatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Models.IgdbEntities.Genre.UpdatedAt))]
	public partial GenreOutputDto ToDto(IGDB.Models.IgdbEntities.Genre genre);

	public partial List<GenreOutputDto> ToDto(List<IGDB.Models.IgdbEntities.Genre> genre);
}