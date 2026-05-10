using API.Domain.CompanyWebsite.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.CompanyWebsite.Mappers;

[Mapper]
public partial class CompanyWebsiteToCompanyWebsiteOutputDtoMapper
{
	[MapperIgnoreSource(nameof(Models.CompanyWebsite.Company))]
	[MapperIgnoreSource(nameof(Models.CompanyWebsite.CompanyId))]
	[MapperIgnoreSource(nameof(Models.CompanyWebsite.IgdbId))]
	[MapperIgnoreSource(nameof(Models.CompanyWebsite.TypeId))]
	public partial CompanyWebsiteOutputDto ToDto(Models.CompanyWebsite input);

	public partial List<CompanyWebsiteOutputDto> ToDtoList(List<Models.CompanyWebsite> input);
}