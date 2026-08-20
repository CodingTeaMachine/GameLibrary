using API.Domain.Storefront;
using API.Domain.Storefront.Endpoints;
using API.Domain.User.Session.Services;

namespace API.Data.EndpointFilters;

public class StorefrontConnectionFilter(ILogger<StorefrontConnectionFilter> log) : IEndpointFilter
{
	public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
	{
		var sessionService = context.HttpContext.RequestServices.GetRequiredService<ISessionService>();

		var storefrontId = context.GetArgument<PostSync.Input>(0).StorefrontId;

		// TODO: i18n
		if (!SupportedStorefronts.StorefrontIdList.Contains(storefrontId))
		{
			log.LogWarning($"{nameof(InvokeAsync)} >> Storefront {storefrontId} is not supported.");
			return TypedResults.BadRequest("The requested storefront is not yet supported.");
		}

		var connection = await sessionService.GetStorefrontConnectionAsync(storefrontId);

		// TODO: i18n
		if (connection == null)
		{
			log.LogWarning($"{nameof(InvokeAsync)} >> User is not logged into the storefront: {storefrontId}.");
			return TypedResults.BadRequest("User is not logged into the storefront.");
		}

		return await next(context);
	}
}