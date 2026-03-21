using API.Domain.Game.Endpoints;
using API.Domain.Storefront.Endpoints;
using API.Domain.User.Session.Services;

namespace API.Data.EndpointFilters;

public class StorefrontConnectionFilter : IEndpointFilter
{
	public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
	{
		var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionService>();
		
		var storefrontId = context.GetArgument<PostSync.Input>(0).StorefrontId;
		var connection = await sessionService.GetStorefrontConnectionAsync(storefrontId);
		
		// TODO: i18n
		if (connection == null)
			return TypedResults.Problem("User is not logged into the storefront.", statusCode: 401);

		return await next(context);
	}
}