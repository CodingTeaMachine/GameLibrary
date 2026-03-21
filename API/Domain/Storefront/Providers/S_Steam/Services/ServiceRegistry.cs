using API.Domain.Game.Services;
using API.Domain.Storefront.Providers.S_Steam.Helpers;
using API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;
using API.Domain.Storefront.Services;
using Common;
using Common.Attributes;
using IGDB.Client;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ILoginSteamService, LoginSteamService>();
		registry.AddScoped<OpenIdVerifier>();
		registry.AddScoped<ISyncLibraryService, SyncLibraryService>();
		registry.AddScoped<ISteamApiService, SteamApiService>();
	}
}