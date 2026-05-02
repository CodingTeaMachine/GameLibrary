using API.Data.Converters;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;

namespace API.Data.Mappers.Igdb;

public class
	IgdbCompanyWebsiteToCompanyWebsiteMapper : IMapper<CompanyWebsite, Domain.CompanyWebsite.Models.CompanyWebsite>
{
	public Domain.CompanyWebsite.Models.CompanyWebsite Map(CompanyWebsite input)
	{
		return new Domain.CompanyWebsite.Models.CompanyWebsite
		{
			IgdbId = input.Id,
			Trusted = input.Trusted ?? false,
			Url = input.Url ?? "",
			WebsiteTypeId = WebsiteTypeConst.All.Single(w => w.Id == input.Type!.Id).Id
		};
	}
}