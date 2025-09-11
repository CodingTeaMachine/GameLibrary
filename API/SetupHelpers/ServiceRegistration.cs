using Backend.Data;
using Backend.Domain.LibraryProviders;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.LibraryProviders.Steam;
using Backend.Domain.User.ApplicationUser;
using Backend.Domain.User.Auth;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;

namespace Backend.SetupHelpers;

public static class ServiceRegistration
{
    public static void ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IUserDetailService, UserDetailService>();
        services.AddScoped<IApplicationUserService, ApplicationUserService>();

        services.AddScoped<ILibraryProviderService, LibraryProviderService>();
        services.AddScoped<ILibraryProviderLoginService, LibraryProviderLoginService>();
        services.AddScoped<ISteamService, SteamService>();

        services.AddScoped(typeof(GenericRepository<>));
    }
}