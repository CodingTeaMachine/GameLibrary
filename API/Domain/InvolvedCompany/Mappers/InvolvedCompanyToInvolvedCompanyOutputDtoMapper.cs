using API.Domain.Company.Mappers;
using API.Domain.InvolvedCompany.Models;
using Riok.Mapperly.Abstractions;

namespace API.Domain.InvolvedCompany.Mappers;

[Mapper]
public partial class InvolvedCompanyToInvolvedCompanyOutputDtoMapper(CompanyToCompanyOutputDtoMapper companyMapper)
{
	[UseMapper]
	private readonly CompanyToCompanyOutputDtoMapper _companyMapper = companyMapper;

	[MapperIgnoreSource(nameof(Models.InvolvedCompany.GameId))]
	[MapperIgnoreSource(nameof(Models.InvolvedCompany.Game))]
	public partial InvolvedCompanyOutputDto ToDto(Models.InvolvedCompany input);
}