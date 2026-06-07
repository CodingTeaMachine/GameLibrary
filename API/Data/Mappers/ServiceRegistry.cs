using API.Data.Converters;
using API.Data.Mappers.Igdb;
using Common;
using Common.Attributes;
using IGDB.Client.Models.IgdbEntities;

namespace API.Data.Mappers;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry
			.AddScoped<IMapper<CompanyWebsite, Domain.CompanyWebsite.Models.CompanyWebsite>,
				IgdbCompanyWebsiteToCompanyWebsiteMapper>();
		registry.AddScoped<IMapper<Company, Domain.Company.Models.Company>, IgdbCompanyToCompanyMapper>();
		registry
			.AddScoped<IMapper<InvolvedCompany, Domain.InvolvedCompany.Models.InvolvedCompany>,
				IgdbInvolvedCompanyToInvolvedCompanyMapper>();
	}
}