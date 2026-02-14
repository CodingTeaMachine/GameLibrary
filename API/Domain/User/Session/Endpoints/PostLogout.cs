using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.User.Session.Endpoints;

public sealed class PostLogout : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/logout", HandleAsync);

	private record Input(string RefreshToken);
	
	private static async Task<Ok> HandleAsync(
		[FromServices] ISessionService service,
		[FromBody] Input request
	)
	{
		await service.InvalidateRefreshTokenAsync(request.RefreshToken);
		
		return TypedResults.Ok();
	}
}