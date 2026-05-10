using API.Domain.LanguageSupportType.Mappers;
using Common;

namespace API.Domain.LanguageSupportType;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<IgdbLanguageSupportTypeToLanguageSupportTypeOutputDtoMapper>();
	}
}