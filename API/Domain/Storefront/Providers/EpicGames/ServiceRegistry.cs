using API.Domain.Game.Handlers.Sync;
using API.Domain.Storefront.Providers.EpicGames.Handlers;
using API.Domain.Storefront.Providers.EpicGames.Services;
using Common;

namespace API.Domain.Storefront.Providers.EpicGames;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISyncStorefrontHandler, SyncEpicGamesHandler>();

		registry.AddScoped<IEpicGamesLibraryService, EpicGamesLibraryService>();
		registry.AddScoped<IEpicGamesAuthService, EpicGamesAuthService>();
	}
}