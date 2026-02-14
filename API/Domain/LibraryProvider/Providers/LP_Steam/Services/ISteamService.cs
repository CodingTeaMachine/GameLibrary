namespace API.Domain.LibraryProvider.Providers.LP_Steam.Services;

public interface ISteamService
{
    public string GetSteamUrl(string returnUrl);
    public string? GetSteamIdFromClaimsAsync(HttpContext context);
}