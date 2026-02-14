using ApiCommon;
using Common.Attributes;

namespace API.Domain.User.Session.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoints = builder.MapGroup("/session");

		endpoints.MapAuthorizedGroup()
			.MapEndpoint<GetUser>()
			.MapEndpoint<PostLogout>();
	}
}