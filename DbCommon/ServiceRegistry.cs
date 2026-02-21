using Common;
using Common.Attributes;
using DbCommon.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DbCommon;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.SystemComponent;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped(typeof(GenericRepository<,>), typeof(GenericRepository<,>));
	}
}