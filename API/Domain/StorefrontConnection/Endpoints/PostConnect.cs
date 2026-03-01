using API.Domain.StorefrontConnection.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.StorefrontConnection.Endpoints;

public sealed class PostConnect : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app
		.MapPost("/connect", HandleAsync)
		.WithSummary("Connects a storefront to the application");
	
	private sealed record Input(long StorefrontId, string Token);
	
	private static async Task<Ok> HandleAsync(
		[FromBody] Input request,
		[FromServices] IStorefrontLoginService service,
		[FromServices] ISessionService sessionService,
		[FromServices] ILogger<PostConnect> logger
	)
	{
		var user = await sessionService.GetCurrentUserAsync();
		
		var login = new Models.StorefrontConnection
		{
			UserId = user!.Id,
			StorefrontId = request.StorefrontId,
			Token = request.Token
		};
		
		logger.LogInformation("Saving store front login");
		
		await service.CreateAsync(login);
		
		return TypedResults.Ok();
	}
}