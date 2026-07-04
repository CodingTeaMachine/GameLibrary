using API.Domain.Storefront.Providers.EpicGames.Services;
using API.Domain.StorefrontConnection.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Providers.EpicGames.Endpoints;

public class PostLogin : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/login", Handle);

	private sealed record Input(string Code);

	private static async Task<Ok> Handle(
		[FromBody] Input input,
		[FromServices] IEpicGamesAuthService epicGamesAuthService,
		[FromServices] IStorefrontConnectionService connectionService,
		[FromServices] ISessionService sessionService
	)
	{
		var user = await sessionService.GetCurrentUserAsync();

		var epicGamesLogin = await epicGamesAuthService.GetAccessTokenFromEpicGamesAsync(input.Code);

		var model = new StorefrontConnection.Models.StorefrontConnection
		{
			UserId = user!.Id,
			StorefrontId = Storefronts.EpicGamesStore,
			Token = epicGamesLogin.AccessToken,
			RefreshToken = epicGamesLogin.RefreshToken,
			TokenExpiresAt = DateTime.UtcNow.AddSeconds(epicGamesLogin.ExpiresIn),
			RefreshTokenExpiresAt = DateTime.UtcNow.AddSeconds(epicGamesLogin.RefreshExpiresIn),
			ExternalAccountId = epicGamesLogin.AccountId,
		};

		await connectionService.CreateAsync(model);

		return TypedResults.Ok();
	}
}