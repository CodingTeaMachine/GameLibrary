using Common;
using Common.Attributes;

namespace API.Domain.Library.Models.Game.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IGameService, GameService>();
	}
}