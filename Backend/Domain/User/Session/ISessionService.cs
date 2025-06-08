using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.Session;

public interface ISessionService
{
    public Task<IdentityUser?> GetCurrentUserAsync();
}