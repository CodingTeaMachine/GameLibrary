using ApiCommon;
using Common.Attributes;

namespace API.Domain.User.Auth.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var endpoints = builder.MapGroup("/auth");

		endpoints.MapPublicGroup()
			.MapEndpoint<PostRegister>();
	}
}