using ApiCommon;
using Common.Attributes;

namespace API.Domain.Storefront.Providers.S_Steam.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoints = builder.MapGroup("/storefront/steam");

		endpoints.MapPublicGroup()
			.MapEndpoint<GetLogin>()
			.MapEndpoint<GetCallback>();

		endpoints.MapAuthorizedGroup()
			.MapEndpoint<GetSync>();
	}
}