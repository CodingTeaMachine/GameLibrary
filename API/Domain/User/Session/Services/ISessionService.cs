namespace API.Domain.User.Session.Services;

public interface ISessionService
{
    public Task<ApplicationUser.Models.ApplicationUser?> GetCurrentUserAsync();
    public Task InvalidateRefreshTokenAsync(string refreshToken);
    public Task<bool> ValidateRefreshTokenAsync(string refreshToken);
    public Task<StorefrontConnection.Models.StorefrontConnection?> GetStorefrontConnectionAsync(long storefrontId);
}