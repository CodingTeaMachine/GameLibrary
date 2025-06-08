using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.Session;

public class SessionService(UserManager<IdentityUser> userManager, IHttpContextAccessor httpContextAccessor) : ISessionService
{
    public async Task<IdentityUser?> GetCurrentUserAsync()
    {
        var user = httpContextAccessor.HttpContext?.User;
        
        return user != null 
            ? await userManager.GetUserAsync(user) 
            : null;
    }
}