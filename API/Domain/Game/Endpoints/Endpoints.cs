using ApiCommon;

namespace API.Domain.Game.Endpoints;

public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var groups = builder.MapGroup("/games");

		groups
			.MapEndpoint<PostList>();

	}
}