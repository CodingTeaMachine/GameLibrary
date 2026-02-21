using Common;
using Common.Attributes;

namespace API.Domain.Storefront.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IStorefrontService, StorefrontService>();
	}
}