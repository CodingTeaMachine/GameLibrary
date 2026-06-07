using API.Data.Converters;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;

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
			TypeId = WebsiteTypeConst.All.Single(w => w.Id == input.Type!.Id).Id
		};
	}
}