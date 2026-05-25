using System.Net.Mime;
using System.Text.Json;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Stores;
using ApiCommon;
using ApiCommon.Headers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace API.Domain.Storefront.Endpoints;

public class GetSyncProgress : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/sync/{jobId:guid}/progress", Handle);

	private static async Task Handle(
		HttpContext httpContext,
		[FromRoute] Guid jobId,
		[FromServices] ISyncJobStore store,
		CancellationToken ct
	)
	{
		httpContext.Response.Headers.Append(HeaderNames.ContentType, MediaTypeNames.Text.EventStream);
		httpContext.Response.Headers.Append(HeaderNames.CacheControl, CacheControlHeaderValue.NoCacheString);
		httpContext.Response.Headers.Append(CustomHeaderNames.XAccelBuffering, XAccelBufferingNames.No);

		await foreach (var update in store.WatchAsync(jobId, ct))
		{
			await httpContext.Response.WriteAsync($"data: {JsonSerializer.Serialize(update)}\n\n", ct);
			await httpContext.Response.Body.FlushAsync(ct);

			if (update.Status is SyncStatus.Done or SyncStatus.Failed)
				break;
		}
	}
}