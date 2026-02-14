using ApiCommon;
using Common.Attributes;

namespace API.Domain.LibraryProvider.Providers.LP_Steam.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoints = builder.MapGroup("/library-provider/steam");

		endpoints.MapPublicGroup()
			.MapEndpoint<GetLogin>()
			.MapEndpoint<GetCallback>()
			.MapEndpoint<PostList>();
	}
}