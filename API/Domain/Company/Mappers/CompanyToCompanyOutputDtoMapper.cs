using API.Domain.Company.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Company.Mappers;

[Mapper]
public partial class CompanyToCompanyOutputDtoMapper
{
	[MapperIgnoreSource(nameof(Models.Company.Websites))]
	[MapperIgnoreSource(nameof(Models.Company.InvolvedCompanies))]
	[MapperIgnoreSource(nameof(Models.Company.IgdbId))]
	public partial CompanyOutputDto ToDto(Models.Company company);


	public partial List<CompanyOutputDto> ToDtoList(List<Models.Company> companies);
}