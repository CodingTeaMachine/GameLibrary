using API.Domain.Game.Stores;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Endpoints;

public class DeleteCancelSync : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapDelete("/sync/{jobId:guid}", Handle);

	private static NoContent Handle(
		[FromRoute] Guid jobId,
		[FromServices] ISyncJobStore store
	)
	{
		store.Complete(jobId);
		return TypedResults.NoContent();
	}
}