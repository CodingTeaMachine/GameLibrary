using Microsoft.AspNetCore.Http;

namespace LP_Steam.Services;

public interface ISteamService
{
    public string GetSteamUrl(string returnUrl);
    public string? GetSteamIdFromClaimsAsync(HttpContext context);
}