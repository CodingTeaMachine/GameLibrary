using API.Data.EndpointFilters;
using API.Domain.Game.Services;
using API.Domain.Game.Services.Sync;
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
		[FromServices] ISyncLibraryService syncLibraryService,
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
			StorefrontId = request.StorefrontId
		};

		try
		{
			try
			{
				if (request.StorefrontId == Storefronts.All)
				{
					foreach (var storefrontId in SupportedStorefronts.StorefrontIdList)
					{
						logger.LogInformation("Syncing all games for storefront {StorefrontId}", storefrontId);
						await syncLibraryService.SyncAsync(storefrontId);
					}
				}
				else
				{
					logger.LogInformation("Syncing games for storefront {StorefrontId}", request.StorefrontId);
					await syncLibraryService.SyncAsync(request.StorefrontId);
				}
			}
			catch (Exception ex)
			{
				logger.LogError("Error syncing games: {Message} \n {StackTrace}", ex.Message, ex.StackTrace);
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