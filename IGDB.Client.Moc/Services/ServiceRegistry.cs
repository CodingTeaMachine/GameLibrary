using Common;
using Common.Attributes;
using IGDB.Client.Services.Auth;
using IGDB.Client.Services.Games;
using IGDB.Client.TokenManager;
using IGDB.Moc.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using IgdbAuthService = IGDB.Moc.Services.Auth.IgdbAuthService;
using IgdbGameService = IGDB.Moc.Services.Games.IgdbGameService;

namespace IGDB.Moc.Services;

[Autoloaded]
public class ServiceRegistry(IConfiguration configuration) : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Moc;

	public void RegisterServices(IServiceCollection registry)
	{
		if (!configuration.GetValue<bool>("Features:IGDB_Moc"))
			return;

		registry.AddOptions<MocAuthOptions>().BindConfiguration("Moc:IGDB:Auth");

		registry.AddScoped<IIgdbAuthService, IgdbAuthService>();
		registry.AddScoped<IIgdbGameService, IgdbGameService>();
		registry.AddScoped<ITokenManager, TokenManager.TokenManager>();
	}
}