using API.Domain.LibraryProvider.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.LibraryProvider.Endpoints;

public sealed class GetList : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app
		.MapGet("/list", HandleAsync);

	private sealed record Output(int Id, string Name);

	private static async Task<Ok<List<Output>>> HandleAsync(
		[FromServices] ILibraryProviderService service	
	)
	{
		var list =(await service.ListAsync())
			.Select(lp => new Output(lp.Id, lp.Name))
			.ToList();

		return TypedResults.Ok(list);
	}
}