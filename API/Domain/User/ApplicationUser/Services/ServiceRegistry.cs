using Common;

namespace API.Domain.User.ApplicationUser.Services;

public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IApplicationUserService, ApplicationUserService>();
	}
}