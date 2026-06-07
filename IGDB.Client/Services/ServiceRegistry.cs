using Common;
using Common.Attributes;
using IGDB.Client.Client;
using IGDB.Client.Services.Auth;
using IGDB.Client.Services.Games;
using IGDB.Client.TokenManager;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace IGDB.Client.Services;

[Autoloaded]
public class ServiceRegistry(IConfiguration configuration) : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.SystemComponent;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IIgdbAuthService, IgdbAuthService>();
		registry.AddScoped<ITokenManager, TokenManager.TokenManager>();
		registry.AddScoped<IIgdbClient, IgdbClient>();
		registry.AddScoped<IIgdbGameService, IgdbGameService>();
	}
}