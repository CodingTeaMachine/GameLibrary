using API.Data.DataHandling.SortAndFilter;
using API.Domain.Game.Mappers.OutputMappers;
using API.Domain.Game.Models.Outputs;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public sealed class PostList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/list", Handle);

	private sealed record Input : QueryableEntityInput;

	private sealed record Output(IEnumerable<GameListResult> Games);

	private static async Task<Ok<Output>> Handle(
		[FromBody] Input request,
		[FromServices] IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
		[FromServices] ISessionService sessionService,
		[FromServices] IUserOwnedGameOnStorefrontToGameListResultMapper mapper)
	{
		ApplicationUser user = (await sessionService.GetCurrentUserAsync())!;

		var games = await userOwnedGameOnStorefrontService.ListByUserIdAsync(user.Id, request);

		var output = new Output(Games: mapper.MapList(games));

		return TypedResults.Ok(output);
	}
}