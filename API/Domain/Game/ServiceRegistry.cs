using API.Domain.Game.Mappers;
using API.Domain.Game.Mappers.OutputMappers;
using API.Domain.Game.Resolvers;
using API.Domain.Game.Services;
using API.Domain.Game.Services.Sync;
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
	}
}