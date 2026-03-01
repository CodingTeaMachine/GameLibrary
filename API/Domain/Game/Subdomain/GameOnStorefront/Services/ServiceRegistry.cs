using Common;

namespace API.Domain.Game.Subdomain.GameOnStorefront.Services;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IGameOnStorefrontService, GameOnStorefrontService>();
	}
}