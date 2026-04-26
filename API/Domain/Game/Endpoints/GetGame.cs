using System.Net;
using API.Data.Converters;
using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Services;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using API.Exceptions.HttpError;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public sealed class GetGame : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/{id:long}", Handle);

	private sealed record Input(long Id);

	private sealed record Output(
		GetGameResult Game,
		List<long> OwnedOnStorefronts
	);

	private static async Task<Results<Ok<Output>, NotFound<ApiError>>> Handle(
		[FromRoute] long id,
		[FromServices] IGameService gameService,
		[FromServices] IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
		[FromServices] ISessionService sessionService,
		[FromServices] IMapper<Models.Game, GetGameResult> mapper
	)
	{
		try
		{
			var currentUser = await sessionService.GetCurrentUserAsync();

			var game = await gameService.GetByIdForViewAsync(id);
			var gameOwnedOnStorefronts =
				await userOwnedGameOnStorefrontService.ListByUserIdAndGameIdAsync(currentUser!.Id, id);

			return TypedResults.Ok(new Output
			(
				Game: mapper.Map(game),
				OwnedOnStorefronts: gameOwnedOnStorefronts.Select(ugos => ugos.StorefrontId).ToList()
			));
		}
		catch (KeyNotFoundException e)
		{
			return TypedResults.NotFound(new ApiError
			{
				Status = HttpStatusCode.NotFound,
				Message = e.Message
			});
		}
	}
}