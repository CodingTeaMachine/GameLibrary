using API.Data.Converters;
using API.Domain.Franchise.Filters;
using API.Domain.Franchise.Mappers;
using API.Domain.Franchise.Services;
using Common;

namespace API.Domain.Franchise;

public class ServiceRegistry : IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order => ServiceRegistryRegisterOrder.Service;

	public void RegisterServices(IServiceCollection registry)
	{
		registry.AddSingleton<FranchiseToFranchiseOutputDtoMapper>();
		registry
			.AddSingleton<IMapper<IGDB.Client.Models.IgdbEntities.Franchise, Models.Franchise>,
				IgdbFranchiseToFranchiseMapper>();

		registry.AddScoped<IFranchiseService, FranchiseService>();
		registry.AddScoped<IAlreadySyncedFranchiseFilter, AlreadySyncedFranchiseFilter>();
	}
}