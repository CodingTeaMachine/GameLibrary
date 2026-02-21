using Common;
using Common.Attributes;

namespace API.Domain.User.Detail.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IUserDetailService, UserDetailService>();
	}
}