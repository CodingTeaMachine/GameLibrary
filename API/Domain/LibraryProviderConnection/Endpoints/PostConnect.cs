using API.Domain.LibraryProviderConnection.Models;
using API.Domain.LibraryProviderConnection.Services;
using API.Domain.User.Session;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.LibraryProviderConnection.Endpoints;

public sealed class PostConnect : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app
		.MapPost("/connect", HandleAsync)
		.WithSummary("Connects a library provider to the application");
	
	private sealed record Input(int LibraryProviderId, string Token);
	
	private static async Task<Ok> HandleAsync(
		[FromBody] Input request,
		[FromServices] ILibraryProviderLoginService service,
		[FromServices] ISessionService sessionService,
		[FromServices] ILogger<PostConnect> logger
	)
	{
		var user = await sessionService.GetCurrentUserAsync();
		
		var login = new Models.LibraryProviderConnection
		{
			UserId = user!.Id,
			LibraryProviderId = request.LibraryProviderId,
			Token = request.Token
		};
		
		logger.LogInformation("Saving library provider login");
		
		await service.CreateAsync(login);
		
		return TypedResults.Ok();
	}
}