using API.Domain.InvolvedCompany.Mappers;
using Common;

namespace API.Domain.InvolvedCompany;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<InvolvedCompanyToInvolvedCompanyOutputDtoMapper>();
	}
}