using API.Domain.AgeRating.Mappers;
using Common;

namespace API.Domain.AgeRating;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<AgeRatingToAgeRatingOutputDtoMapper>();
	}
}