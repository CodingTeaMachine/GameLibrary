using Common;
using Common.Attributes;

namespace API.Domain.LibraryProvider.Services;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<ILibraryProviderService, LibraryProviderService>();
	}
}