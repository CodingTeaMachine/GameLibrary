using API.Domain.Genre.Mappers;
using Common;

namespace API.Domain.Genre;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<GenreToGenreOutputDtoMapper>();
	}
}