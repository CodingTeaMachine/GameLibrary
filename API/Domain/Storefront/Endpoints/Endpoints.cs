using ApiCommon;
using Common.Attributes;

namespace API.Domain.Storefront.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoint = builder.MapGroup("/storefront")
			.WithOpenApi();

		endpoint.MapAuthorizedGroup()
			.MapEndpoint<GetList>();
	}
}