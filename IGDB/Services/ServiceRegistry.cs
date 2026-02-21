using Common;
using Common.Attributes;
using IGDB.Client;
using IGDB.Services.Auth;
using IGDB.TokenManager;
using Microsoft.Extensions.DependencyInjection;

namespace IGDB.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.SystemComponent;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IIgdbAuthService, IgdbAuthService>();
		registry.AddScoped<ITokenManager, TokenManager.TokenManager>();
		registry.AddScoped<IIgdbClient, IgdbClient>();
	}
}