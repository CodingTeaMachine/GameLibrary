namespace Backend.Domain.LibraryProviders.Steam;

public interface ISteamService
{
    public string GetSteamUrl(string returnUrl);
    public string? GetSteamIdFromClaimsAsync(HttpContext context);
}