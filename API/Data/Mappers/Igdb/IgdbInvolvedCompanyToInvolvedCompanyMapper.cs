using API.Data.Converters;
using IGDB.Client.Models.IgdbEntities;

namespace API.Data.Mappers.Igdb;

public class
	IgdbInvolvedCompanyToInvolvedCompanyMapper : IMapper<InvolvedCompany, Domain.InvolvedCompany.Models.InvolvedCompany>
{
	public Domain.InvolvedCompany.Models.InvolvedCompany Map(InvolvedCompany input)
	{
		return new Domain.InvolvedCompany.Models.InvolvedCompany
		{
			IsPublisher = input.Publisher ?? false,
			IsDeveloper = input.Developer ?? false,
			IsPorter = input.Porting ?? false,
			IsSupporter = input.Supporting ?? false,
		};
	}
}