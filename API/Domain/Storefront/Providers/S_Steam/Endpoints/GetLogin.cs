using API.Domain.Storefront.Providers.S_Steam.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Providers.S_Steam.Endpoints;

public sealed class GetLogin : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/login", Handle);
	
	private sealed record Output(string LoginUrl);
	
	private static Ok<Output> Handle(
		[FromServices] ILoginSteamService loginSteamService,
		[FromQuery] string returnUrl = "/")
	{
		var response = new Output(LoginUrl: loginSteamService.GetSteamUrl(returnUrl));
		
		return TypedResults.Ok(response);
	}
}