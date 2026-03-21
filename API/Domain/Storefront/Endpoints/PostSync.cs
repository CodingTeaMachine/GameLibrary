using API.Data.EndpointFilters;
using API.Domain.Game.Services;
using API.Domain.User.Session.Services;
using API.Domain.User.SyncLibraryEvent.Models;
using API.Domain.User.SyncLibraryEvent.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.Storefront.Endpoints;

public class PostSync : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapPost("/sync", Handle)
		.AddEndpointFilter<StorefrontConnectionFilter>();
	
	public sealed record Input(int StorefrontId);

	private static async Task<Results<Ok, UnauthorizedHttpResult, BadRequest, InternalServerError<string>>> Handle(
		[FromBody] Input request,
		[FromServices] IEnumerable<ISyncLibraryService> syncLibraryServiceList,
		[FromServices] ISessionService sessionService,
		[FromServices] ISyncLibraryEventService syncLibraryEventService,
		[FromServices] ILogger<PostSync> logger)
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

			if (request.StorefrontId == Storefronts.All)
			{
				try
				{
					foreach (var syncLibraryService in syncLibraryServiceList)
					{
						await syncLibraryService.SyncAsync();
					}
				}
				catch (Exception)
				{
					// Ignore
				}
			}
			else
			{
				ISyncLibraryService? syncLibraryService = syncLibraryServiceList.FirstOrDefault(s => s.StorefrontId == request.StorefrontId);

				if (syncLibraryService == null)
				{
					logger.LogWarning("No sync library service found for storefront id: {StorefrontId}", request.StorefrontId);
					return TypedResults.BadRequest();
				}
				
				await syncLibraryService.SyncAsync();
			}
			
		
			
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