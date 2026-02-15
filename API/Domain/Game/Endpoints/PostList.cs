using API.Domain.Game.Services;
using API.Domain.Storefront.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Game.Endpoints;

public sealed class PostList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/{providerName}/list", Handle)
		.AddEndpointFilter<InputFilter>();

	private sealed record Input(string ProviderName);
	
	private sealed record Output(IEnumerable<Models.Game> Games);
	
	private static async Task<Ok<Output>> Handle([FromRoute] string providerName,  [FromServices] IGameService gameService)
	{
		var games = await gameService.ListAsync();
		
		var output = new Output(Games: games);
		
		return TypedResults.Ok(output);
	}


	private sealed class InputFilter(IStorefrontService storefrontService) : IEndpointFilter
	{
		public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
		{
			var providerName = (string)context.Arguments[0]!;
			
			if(providerName.Equals("all"))
				return await next(context);

			var lpExistsByUrlName = await storefrontService.ExistsByUrlNameAsync(providerName);

			if (!lpExistsByUrlName)
				return Results.BadRequest("Unsupported Storefront"); // TODO: i18n
			
			return await next(context);

		}
	}
}