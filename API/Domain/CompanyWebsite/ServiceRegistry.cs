using API.Domain.CompanyWebsite.Mappers;
using Common;

namespace API.Domain.CompanyWebsite;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<CompanyWebsiteToCompanyWebsiteOutputDtoMapper>();
	}
}