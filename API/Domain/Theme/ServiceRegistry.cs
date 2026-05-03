using API.Domain.Theme.Mappers;
using Common;

namespace API.Domain.Theme;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<ThemeToThemeOutputDtoMapper>();
	}
}