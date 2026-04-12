using ApiCommon;

namespace API.Domain.Game.Endpoints;

public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var groups = builder.MapGroup("/games");

		groups.MapAuthorizedGroup()
			.MapEndpoint<PostList>();

		groups.MapPublicGroup()
			.MapEndpoint<GetCoverImage>();

		var group = builder.MapGroup("/game");

		group.MapAuthorizedGroup()
			.MapEndpoint<GetGame>();
	}
}