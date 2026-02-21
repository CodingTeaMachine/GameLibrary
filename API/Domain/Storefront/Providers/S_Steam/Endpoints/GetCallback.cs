using API.Domain.Storefront.Providers.S_Steam.Helpers;
using API.Domain.Storefront.Providers.S_Steam.Services;
using ApiCommon;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Providers.S_Steam.Endpoints;

public class GetCallback : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/callback", HandleAsync);
	
	private static async Task<IResult> HandleAsync(
		HttpContext httpContent,
		[FromServices] ILogger<GetCallback> logger,
		[FromServices] OpenIdVerifier openIdVerifier, 
		[FromServices] ILoginSteamService loginSteamService,
		[FromQuery] string returnUrl = "/"
	)
	{
		var isValid = await openIdVerifier.Verify(httpContent.Request.Query);

		if (!isValid)
		{
			throw new Exception("Invalid Steam OpenID response");
		}
		
		var steamId = loginSteamService.GetSteamIdFromClaimsAsync(httpContent);

		if (string.IsNullOrEmpty(steamId))
		{
			throw new Exception("Could not extract Steam ID from OpenId response");
		}
		
		logger.LogInformation("Steam Id successfully requested! ({SteamId})", steamId);
		
		var redirectUrl = returnUrl + "?steamId=" + steamId;
		return Results.Redirect(redirectUrl);
	}
}