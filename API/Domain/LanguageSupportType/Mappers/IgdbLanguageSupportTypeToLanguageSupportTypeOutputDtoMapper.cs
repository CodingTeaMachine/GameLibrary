using API.Domain.LanguageSupportType.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.LanguageSupportType.Mappers;

[Mapper]
public partial class IgdbLanguageSupportTypeToLanguageSupportTypeOutputDtoMapper
{
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.LanguageSupportType.CreatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.LanguageSupportType.UpdatedAt))]
	[MapperIgnoreSource(nameof(IGDB.Client.Models.IgdbEntities.LanguageSupportType.Checksum))]
	public partial LanguageSupportTypeOutputDto ToDto(IGDB.Client.Models.IgdbEntities.LanguageSupportType input);
}