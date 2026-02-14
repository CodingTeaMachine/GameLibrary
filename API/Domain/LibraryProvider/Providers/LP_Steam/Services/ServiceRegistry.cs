using API.Domain.LibraryProvider.Providers.LP_Steam.Helpers;
using Common;
using Common.Attributes;

namespace API.Domain.LibraryProvider.Providers.LP_Steam.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISteamService, SteamService>();
		registry.AddScoped<OpenIdVerifier>();
	}
}