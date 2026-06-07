using API.Domain.Genre.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Genre.Mappers;

[Mapper]
public partial class GenreToGenreOutputDtoMapper
{
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.Url))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.Checksum))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.CreatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.Genre.UpdatedAt))]
	public partial GenreOutputDto ToDto(IGDB.Client.Models.IgdbEntities.Genre genre);

	public partial List<GenreOutputDto> ToDto(List<IGDB.Client.Models.IgdbEntities.Genre> genre);
}