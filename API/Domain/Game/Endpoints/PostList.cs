using API.Data.DataHandling.SortAndFilter;
using API.Domain.Game.Mappers.OutputMappers;
using API.Domain.Game.Models.Outputs;
using API.Domain.Storefront;
using API.Domain.Storefront.Services;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public sealed class PostList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/list", Handle)
		.AddEndpointFilter<InputFilter>();

	private sealed record Input(long StorefrontId) : QueryableEntityInput;

	private sealed record Output(IEnumerable<GameListResult> Games);

	private static async Task<Ok<Output>> Handle(
		[FromBody] Input request,
		[FromServices] IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
		[FromServices] ISessionService sessionService,
		[FromServices] UserOwnedGameOnStorefrontToGameListResultMapper mapper)
	{
		ApplicationUser user = (await sessionService.GetCurrentUserAsync())!;

		var games = await userOwnedGameOnStorefrontService.ListByUserIdAsync(user.Id, request.StorefrontId, request);

		var output = new Output(Games: mapper.MapList(games));

		return TypedResults.Ok(output);
	}


	private sealed class InputFilter(IStorefrontService storefrontService) : IEndpointFilter
	{
		public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context,
			EndpointFilterDelegate next)
		{
			var storefrontId = context.Arguments.OfType<Input>().First().StorefrontId;

			if (storefrontId == Storefronts.All)
				return await next(context);

			var lpExistsByUrlName = await storefrontService.ExistsByIdAsync(storefrontId);

			if (!lpExistsByUrlName)
				return Results.BadRequest("Unsupported Storefront"); // TODO: i18n

			return await next(context);
		}
	}
}