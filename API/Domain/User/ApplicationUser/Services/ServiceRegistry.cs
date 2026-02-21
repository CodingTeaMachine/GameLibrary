using Common;

namespace API.Domain.User.ApplicationUser.Services;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IApplicationUserService, ApplicationUserService>();
	}
}