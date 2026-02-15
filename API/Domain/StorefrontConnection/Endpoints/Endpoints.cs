using ApiCommon;
using Common.Attributes;

namespace API.Domain.StorefrontConnection.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoint = builder.MapGroup("/storefront/connections");

		endpoint
			.MapAuthorizedGroup()
			.MapEndpoint<PostConnect>();
		
	}
}