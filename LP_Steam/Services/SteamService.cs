using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace LP_Steam.Services;

public class SteamService(IConfiguration configuration) : ISteamService
{
    public string GetSteamUrl(string returnUrl)
    {
        var realm = configuration["LibraryProviders:Steam:Realm"] ?? "http://localhost:3000";
        var steamOpenIdUrl = configuration["LibraryProviders:Steam:LoginUrl"];

        var parameters = new Dictionary<string, string>
        {
            { "openid.ns", "http://specs.openid.net/auth/2.0" },
            { "openid.mode", "checkid_setup" },
            { "openid.claimed_id", "http://specs.openid.net/auth/2.0/identifier_select" },
            { "openid.identity", "http://specs.openid.net/auth/2.0/identifier_select" },
            { "openid.return_to", $"{realm}/api/library-provider/steam/callback?returnUrl={Uri.EscapeDataString(returnUrl)}" },
            { "openid.realm", realm }
        };
        
        var queryString = string.Join("&", parameters.Select(p => $"{p.Key}={p.Value}"));
        return $"{steamOpenIdUrl}?{queryString}";
    }

    public string? GetSteamIdFromClaimsAsync(HttpContext context)
    {
        // Extract Steam ID from the OpenID response
        var claimedId = context.Request.Query["openid.claimed_id"].FirstOrDefault();
            
        if (string.IsNullOrEmpty(claimedId))
            return null;

        // Steam ID is at the end of the claimed_id URL
        var match = Regex.Match(claimedId, @"https://steamcommunity\.com/openid/id/(\d+)");
        return match.Success ? match.Groups[1].Value : null;

    }
}