using API.Domain.Storefront.Providers.S_Steam.Helpers;
using Common;
using Common.Attributes;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISteamService, SteamService>();
		registry.AddScoped<OpenIdVerifier>();
	}
}