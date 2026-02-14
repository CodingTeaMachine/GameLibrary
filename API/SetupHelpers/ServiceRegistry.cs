using API.Data;
using API.Domain.User.Detail;
using API.Domain.User.Detail.Services;
using API.Domain.User.Session;
using API.Domain.User.Session.Services;
using Common;
using Common.Attributes;

namespace API.SetupHelpers;

[Autoloaded]
public class ServiceRegistry : IServiceRegistry
{
    public void RegisterServices(IServiceCollection registry)
    {
        registry.AddScoped(typeof(GenericRepository<>));
    }
}