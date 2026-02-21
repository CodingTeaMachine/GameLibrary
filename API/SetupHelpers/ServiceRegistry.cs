using Common;
using Common.Attributes;

namespace API.SetupHelpers;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
    public ServiceRegistryRegisterOrder Order { get; } = ServiceRegistryRegisterOrder.Service;

    public void RegisterServices(IServiceCollection registry)
    {
        
    }
}