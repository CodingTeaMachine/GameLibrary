using ApiCommon;
using LP_Steam.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace LP_Steam.Endpoints;

public sealed class GetLogin : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/login", Handle);
	
	private sealed record Output(string LoginUrl);
	
	private static Ok<Output> Handle(
		[FromServices] ISteamService steamService,
		[FromQuery] string returnUrl = "/")
	{
		var response = new Output(LoginUrl: steamService.GetSteamUrl(returnUrl));
		
		return TypedResults.Ok(response);
	}
}