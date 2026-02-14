using Common;
using Common.Attributes;

namespace API.Domain.User.Auth.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IAuthService, AuthService>();
	}
}