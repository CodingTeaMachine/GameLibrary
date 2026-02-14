using ApiCommon;
using LP_Steam.Helpers;
using LP_Steam.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Logging;

namespace LP_Steam.Endpoints;

public class GetCallback : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/callback", HandleAsync);
	
	private static async Task<IResult> HandleAsync(
		HttpContext httpContent,
		[FromServices] ILogger<GetCallback> logger,
		[FromServices] OpenIdVerifier openIdVerifier, 
		[FromServices] ISteamService steamService,
		[FromQuery] string returnUrl = "/"
	)
	{
		var isValid = await openIdVerifier.Verify(httpContent.Request.Query);

		if (!isValid)
		{
			throw new Exception("Invalid Steam OpenID response");
		}
		
		var steamId = steamService.GetSteamIdFromClaimsAsync(httpContent);

		if (string.IsNullOrEmpty(steamId))
		{
			throw new Exception("Could not extract Steam ID from OpenId response");
		}
		
		logger.LogInformation("Steam Id successfully requested! ({SteamId})", steamId);
		
		var redirectUrl = returnUrl + "?steamId=" + steamId;
		return Results.Redirect(redirectUrl);
	}
}