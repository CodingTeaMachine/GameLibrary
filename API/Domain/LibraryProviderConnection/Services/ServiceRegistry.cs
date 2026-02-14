using Common;
using Common.Attributes;

namespace API.Domain.LibraryProviderConnection.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ILibraryProviderLoginService, LibraryProviderLoginService>();
	}
}