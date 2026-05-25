using API.Domain.Game.Mappers;
using API.Domain.Game.Mappers.OutputMappers;
using API.Domain.Game.Queues;
using API.Domain.Game.Resolvers;
using API.Domain.Game.Services;
using API.Domain.Game.Services.Sync;
using API.Domain.Game.Stores;
using API.Domain.Game.Workers;
using Common;
using Common.Attributes;

namespace API.Domain.Game;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IGameService, GameService>();
		registry.AddScoped<IGameViewService, GameViewService>();

		registry.AddScoped<ISyncStorefrontHandlerResolver, SyncStorefrontHandlerResolver>();
		registry.AddScoped<ISyncLibraryService, SyncLibraryService>();
		registry.AddScoped<ISyncCoverImageService, SyncCoverImageService>();
		registry.AddScoped<IgdbExternalGameToGameMapper>();
		registry.AddScoped<ISyncGamesToUserUnit, SyncGamesToUserUnit>();


		registry
			.AddScoped<IUserOwnedGameOnStorefrontToGameListResultMapper,
				UserOwnedGameOnStorefrontToGameListResultMapper>();

		registry.AddScoped<GameToGameViewOutputDtoMapper>();

		registry.AddScoped<ICoverImageUrlResolver, CoverImageUrlResolver>();

		registry.AddSingleton<ISyncJobStore, SyncJobStore>();
		registry.AddSingleton<ISyncJobQueue, SyncJobQueue>();
		registry.AddHostedService<SyncWorker>();
	}
}