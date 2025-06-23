namespace Backend.Domain.User.Session;

public interface ISessionService
{
    public Task<ApplicationUser.ApplicationUser?> GetCurrentUserAsync();
    public Task InvalidateRefreshTokenAsync(string refreshToken);
    public Task<bool> ValidateRefreshTokenAsync(string refreshToken);
}