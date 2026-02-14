using Common;
using Common.Attributes;

namespace API.Domain.User.Session.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISessionService, SessionService>();
		registry.AddScoped<IGetUserService, GetUserService>();
	}
}