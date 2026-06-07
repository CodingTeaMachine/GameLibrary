using API.Data.Converters;
using IGDB.Client.Models.IgdbEntities;

namespace API.Data.Mappers.Igdb;

public class IgdbCompanyToCompanyMapper(
	IMapper<CompanyWebsite, Domain.CompanyWebsite.Models.CompanyWebsite> companyWebsiteMapper
) : IMapper<Company, Domain.Company.Models.Company>
{
	public Domain.Company.Models.Company Map(Company input)
	{
		return new Domain.Company.Models.Company
		{
			IgdbId = input.Id,
			Name = input.Name!,
			Slug = input.Slug ?? "",
			Websites = input.Websites?.Select(companyWebsiteMapper.Map).ToList() ?? [],
		};
	}
}