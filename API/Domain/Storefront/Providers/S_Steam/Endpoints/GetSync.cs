using API.Data.EndpointFilters;
using API.Domain.Storefront.Services;
using API.Domain.User.Session.Services;
using API.Domain.User.SyncLibraryEvent.Models;
using API.Domain.User.SyncLibraryEvent.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Providers.S_Steam.Endpoints;

public class GetSync : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/sync", Handle)
		.AddEndpointFilter(new StorefrontConnectionFilter(Storefronts.Steam));

	private static async Task<Results<Ok, UnauthorizedHttpResult, InternalServerError<string>>> Handle(
		[FromKeyedServices("steam")] ISyncLibraryService syncLibraryService,
		[FromServices] ISessionService sessionService,
		[FromServices] ISyncLibraryEventService syncLibraryEventService
		)
	{
		
		var user = await sessionService.GetCurrentUserAsync();
		ArgumentNullException.ThrowIfNull(user);

		var syncEvent = new SyncLibraryEvent
		{
			UserId = user.Id,
			StartTime = DateTime.UtcNow,
			StorefrontId = Storefronts.Steam
		};
		
		try
		{
			var storefrontConnection = await sessionService.GetStorefrontConnectionAsync(Storefronts.Steam);
			await syncLibraryService.SyncAsync(storefrontConnection!.Token);
			
			syncEvent.EndTime = DateTime.UtcNow;
			syncEvent.SyncResult = SyncResult.Succeeded;
			await syncLibraryEventService.CreateAsync(syncEvent);
		}
		catch (UnauthorizedAccessException)
		{
			syncEvent.EndTime = DateTime.UtcNow;
			syncEvent.SyncResult = SyncResult.Failed;
			await syncLibraryEventService.CreateAsync(syncEvent);
			return TypedResults.Unauthorized();
		}
		catch (Exception e)
		{
			syncEvent.EndTime = DateTime.UtcNow;
			syncEvent.SyncResult = SyncResult.Failed;
			await syncLibraryEventService.CreateAsync(syncEvent);
			return TypedResults.InternalServerError(e.Message);
		}
		
		return TypedResults.Ok();
	
	}
}