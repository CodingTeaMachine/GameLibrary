using ApiCommon;

namespace API.Domain.Storefront.Providers.EpicGames.Endpoints;

public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var group = builder.MapAuthorizedGroup("/storefront/epicgames");

		group.MapEndpoint<PostLogin>();
	}
}