using Microsoft.Extensions.DependencyInjection;

namespace Common;

public interface IServiceRegistry
{
	public void RegisterServices(IServiceCollection registry);
}