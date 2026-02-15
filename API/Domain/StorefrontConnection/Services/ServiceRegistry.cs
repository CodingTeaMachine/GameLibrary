using Common;
using Common.Attributes;

namespace API.Domain.StorefrontConnection.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IStorefrontLoginService, StorefrontLoginService>();
	}
}