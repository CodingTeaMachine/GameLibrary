using ApiCommon;
using Common.Attributes;

namespace API.Domain.Storefront.Endpoints;

[Autoloaded]
public class Endpoints : IEndpointProvider
{
	public void RegisterEndpoints(IEndpointRouteBuilder builder)
	{
		var group = builder.MapGroup("/storefront");

		group.MapAuthorizedGroup()
			.MapEndpoint<GetList>();


		group.MapAuthorizedGroup()
			.MapEndpoint<GetSyncProgress>()
			.MapEndpoint<PostSync>()
			.MapEndpoint<DeleteCancelSync>();
	}
}