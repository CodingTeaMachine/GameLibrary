using API.Domain.Game.Services.Sync.Pipe.Steps;
using Common;
using Common.Attributes;

namespace API.Domain.Game.Services.Sync.Pipe;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ISyncPipelineStep, ResolveStorefrontHandlerStep>();
		registry.AddScoped<ISyncPipelineStep, FetchStorefrontGamesStep>();
		registry.AddScoped<ISyncPipelineStep, FilterAlreadySyncedStep>();
		registry.AddScoped<ISyncPipelineStep, FetchIgdbDataStep>();
		registry.AddScoped<ISyncPipelineStep, FetchStorefrontFallbackGamesStep>();
		registry.AddScoped<ISyncPipelineStep, PersistGamesStep>();

		registry.AddScoped<ISyncPipelineRunner, SyncPipelineRunner>();
	}
}