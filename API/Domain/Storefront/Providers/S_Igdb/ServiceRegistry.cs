using API.Domain.Storefront.Providers.S_Igdb.Handlers;
using Common;
using Common.Attributes;

namespace API.Domain.Storefront.Providers.S_Igdb;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISyncIgdbHandler, SyncIgdbHandler>();
	}
}