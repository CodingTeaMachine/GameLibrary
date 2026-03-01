using System.Net;
using API.Data;
using API.Exceptions.HttpError;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.Session.Services;

public class SessionService(
    UserManager<ApplicationUser.Models.ApplicationUser> userManager,
    IHttpContextAccessor httpContextAccessor,
    GameLibraryDbContext dbContext) : ISessionService
{
    public async Task<ApplicationUser.Models.ApplicationUser?> GetCurrentUserAsync()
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
    
    public async Task<StorefrontConnection.Models.StorefrontConnection?> GetStorefrontConnectionAsync(long storefrontId)
    {
        var userPrincipal = httpContextAccessor.HttpContext?.User;
        var user = await userManager.GetUserAsync(userPrincipal!);

        return await dbContext.StorefrontLogins.FirstOrDefaultAsync(storefrontLogin => storefrontLogin.UserId == user!.Id && storefrontLogin.StorefrontId == storefrontId);
    }
}