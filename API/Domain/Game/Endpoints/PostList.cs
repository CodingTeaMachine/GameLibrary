using API.Data.DataHandling;
using API.Data.DataHandling.Filter;
using API.Data.Seeders;
using API.Domain.Game.Services;
using API.Domain.Storefront;
using API.Domain.Storefront.Services;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public sealed class PostList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/list", Handle)
		.AddEndpointFilter<InputFilter>();

	private sealed record Input(
		long StorefrontId,
		SortOptions Sort,
		FilterOptions[] Filters
	);

	private sealed record Output(IEnumerable<GameListResult> Games);

	private sealed record GameListResult(long Id, string Name, long StorefrontId, string? CoverUrl = null);

	private static async Task<Ok<Output>> Handle(
		[FromBody] Input request,
		[FromServices] IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
		[FromServices] ISessionService sessionService,
		[FromServices] IServer server)
	{
		ApplicationUser user = (await sessionService.GetCurrentUserAsync())!;

		var games = await userOwnedGameOnStorefrontService.ListByUserIdAsync(user.Id, request.StorefrontId, request.Sort, request.Filters);

		//TODO: Move to Mapper
		var output = new Output(Games: games.Select(ugos => new GameListResult(
			Id: ugos.GameId,
			Name: ugos.Game.Name,
			StorefrontId: ugos.StorefrontId,
			CoverUrl: ugos.Game.CoverId != null ? GetImageUrl(server, ugos.Game.CoverId!) : null
		)));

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

	private static string GetImageUrl(IServer server, string imageId)
	{
		var addresses = server.Features.Get<IServerAddressesFeature>();
		var baseUrl = addresses?.Addresses.FirstOrDefault();

		return $"{baseUrl}/api/games/image/cover/{imageId}";
	}
}