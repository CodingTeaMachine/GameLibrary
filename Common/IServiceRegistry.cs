using Microsoft.Extensions.DependencyInjection;

namespace Common;

public interface IServiceRegistry
{
	public ServiceRegistryRegisterOrder Order { get; }
	public void RegisterServices(IServiceCollection registry);
}