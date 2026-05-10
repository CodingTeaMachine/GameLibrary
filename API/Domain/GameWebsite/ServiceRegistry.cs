using API.Domain.GameWebsite.Mappers;
using Common;

namespace API.Domain.GameWebsite;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<GameWebsiteToGameWebsiteOutputDtoMapper>();
	}
}