using ApiCommon;
using Common.Attributes;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace LP_Steam.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoints = builder.MapGroup("/library-provider/steam");

		endpoints.MapPublicGroup()
			.MapEndpoint<GetLogin>()
			.MapEndpoint<GetCallback>();
	}
}