using API.Domain.Company.Filters;
using API.Domain.Company.Mappers;
using API.Domain.Company.Services;
using Common;

namespace API.Domain.Company;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddScoped<IAlreadySyncedCompanyFilter, AlreadySyncedCompanyFilter>();

		registry.AddScoped<ICompanyService, CompanyService>();

		registry.AddSingleton<CompanyToCompanyOutputDtoMapper>();
	}
}