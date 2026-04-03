namespace API.Domain.Storefront.Providers.Steam.Services;

public interface ILoginSteamService
{
    public string GetSteamUrl(string returnUrl);
    public string? GetSteamIdFromClaimsAsync(HttpContext context);
}