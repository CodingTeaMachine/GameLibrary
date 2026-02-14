using API.Domain.Library.Models.Game.Models;
using API.Domain.Library.Models.Game.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.LibraryProvider.Providers.LP_Steam.Endpoints;

public sealed class PostList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/list", Handle);

	private sealed record Output(IEnumerable<Game> Games);
	
	private static async Task<Ok<Output>> Handle([FromServices] IGameService gameService)
	{
		var games = await gameService.ListAsync();
		
		var output = new Output(Games: games);
		
		return TypedResults.Ok(output);
	}
}