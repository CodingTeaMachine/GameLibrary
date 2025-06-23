using System.Net;
using Backend.Data;
using Backend.Exceptions.HttpError;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Backend.Domain.User.Session;

public class SessionService(
    UserManager<ApplicationUser.ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    GameLibraryDbContext dbContext) : ISessionService
{
    public async Task<ApplicationUser.ApplicationUser?> GetCurrentUserAsync()
    {
        var user = httpContextAccessor.HttpContext?.User;

        return user != null
            ? await userManager.GetUserAsync(user)
            : null;
    }

    public async Task InvalidateRefreshTokenAsync(string refreshToken)
    {
        var userPrincipal = httpContextAccessor.HttpContext?.User;
        var user = await userManager.GetUserAsync(userPrincipal!);

        var invalidatedRefreshToken = new InvalidatedRefreshToken
        {
            RefreshToken = refreshToken,
            UserId = user!.Id,
            InvalidatedAt = DateTime.UtcNow,
        };

        try
        {
            await dbContext.InvalidatedRefreshTokens.AddAsync(invalidatedRefreshToken);
            await dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException e)
        {
            throw new ApiException("Error invalidating refresh token", HttpStatusCode.InternalServerError,
                ApiErrorType.InternalServerError, [e.Message]);
        }
    }

    public async Task<bool> ValidateRefreshTokenAsync(string refreshToken)
    {
        return await dbContext.InvalidatedRefreshTokens.AnyAsync(irt => irt.RefreshToken == refreshToken);
    }
}