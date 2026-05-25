using API.Data.EndpointFilters;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Queues;
using API.Domain.Game.Stores;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Endpoints;

public class PostSync : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/sync", Handle)
		.AddEndpointFilter<StorefrontConnectionFilter>();

	public sealed record Input(int StorefrontId);

	private static async Task<Results<Accepted<Guid>, UnauthorizedHttpResult>> Handle(
		[FromBody] Input request,
		[FromServices] ISyncJobQueue queue,
		[FromServices] ISyncJobStore store,
		[FromServices] ISessionService sessionService
	)
	{
		var user = await sessionService.GetCurrentUserAsync();
		ArgumentNullException.ThrowIfNull(user);

		var jobId = store.CreateJob();
		var job = new SyncJob(jobId, user.Id, request.StorefrontId);
		queue.Enqueue(job);

		return TypedResults.Accepted($"/sync/{jobId}/progress", jobId);
	}
}