using API.Data.EndpointFilters;
using API.Domain.Storefront.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;

namespace API.Domain.Storefront.Providers.S_Steam.Endpoints;

public class GetSync : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/sync", Handle)
		.AddEndpointFilter(new StorefrontConnectionFilter(Storefronts.Steam));

	private static async Task<Results<Ok, UnauthorizedHttpResult, InternalServerError<string>>> Handle([FromKeyedServices("steam")] ISyncLibraryService syncLibraryService)
	{
		try
		{
			await syncLibraryService.SyncAsync();
		}
		catch (UnauthorizedAccessException)
		{
			return TypedResults.Unauthorized();
		}
		catch (Exception e)
		{
			return TypedResults.InternalServerError(e.Message);
		}
		
		return TypedResults.Ok();
	
	}
}