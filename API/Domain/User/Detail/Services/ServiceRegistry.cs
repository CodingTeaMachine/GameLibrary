using Common;
using Common.Attributes;

namespace API.Domain.User.Detail.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IUserDetailService, UserDetailService>();
	}
}