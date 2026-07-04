using API.Domain.Storefront.Providers.Igdb.Handlers;
using Common;
using Common.Attributes;

namespace API.Domain.Storefront.Providers.Igdb;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISyncIgdbHandler, SyncIgdbHandler>();
	}
}