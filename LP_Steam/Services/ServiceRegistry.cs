using Common;
using Common.Attributes;
using LP_Steam.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace LP_Steam.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISteamService, SteamService>();
		registry.AddScoped<OpenIdVerifier>();
	}
}