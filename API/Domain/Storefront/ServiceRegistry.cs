using API.Domain.Storefront.Mappers;
using API.Domain.Storefront.Services;
using Common;
using Common.Attributes;

namespace API.Domain.Storefront;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IStorefrontService, StorefrontService>();

		registry.AddSingleton<IStorefrontIdToIgdbStorefrontMapper, StorefrontIdToIgdbStorefrontMapper>();
	}
}