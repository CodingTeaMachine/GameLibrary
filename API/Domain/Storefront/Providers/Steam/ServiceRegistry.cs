using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Mappers;
using API.Domain.Game.Services.Sync;
using API.Domain.Storefront.Providers.Steam.Handlers;
using API.Domain.Storefront.Providers.Steam.Helpers;
using API.Domain.Storefront.Providers.Steam.Mappers;
using API.Domain.Storefront.Providers.Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.Steam.Services;
using API.Domain.Storefront.Providers.Steam.Services.SteamAPI;
using Common;
using Common.Attributes;

namespace API.Domain.Storefront.Providers.Steam;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ILoginSteamService, LoginSteamService>();
		registry.AddScoped<OpenIdVerifier>();
		registry.AddScoped<ISteamApiService, SteamApiService>();

		registry.AddScoped<ISyncStorefrontHandler, SyncSteamHandler>();

		registry.AddSingleton<IStorefrontGameToGameMapper<SteamGameDto>, SteamGameToGameMapper>();
	}
}