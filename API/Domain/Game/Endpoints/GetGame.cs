using System.Net;
using API.Domain.Game.Mappers.OutputMappers;
using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Services;
using API.Exceptions.HttpError;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public class GetGame : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/{id:long}", Handle);

	private sealed record Input(long Id);

	private sealed record Output(GetGameResult Game);

	private static async Task<Results<Ok<Output>, NotFound<ApiError>>> Handle(
		[FromRoute] long id,
		[FromServices] IGameService service,
		[FromServices] IGameToGetGameResultMapper mapper
	)
	{
		try
		{
			var game = await service.GetByIdAsync(id);

			return TypedResults.Ok(new Output
			(
				Game: mapper.Map(game)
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