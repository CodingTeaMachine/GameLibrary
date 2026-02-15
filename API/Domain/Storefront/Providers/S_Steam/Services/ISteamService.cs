namespace API.Domain.Storefront.Providers.S_Steam.Services;

public interface ISteamService
{
    public string GetSteamUrl(string returnUrl);
    public string? GetSteamIdFromClaimsAsync(HttpContext context);
}