using API.Data.Converters;
using API.Domain.LibraryProvider.Models.Dto;
using API.Domain.User.ApplicationUser.Services;
using API.Domain.User.Detail.Services;
using API.Domain.User.Session.Services;
using ApiCommon;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.User.Session.Endpoints;

public sealed class GetUser : IEndpoint
{
	public static void Map(IEndpointRouteBuilder app) => app.MapGet("/user", HandleAsync);

	private sealed record Output(
		string UserId,
		string? FirstName,
		string? LastName,
		string UserName,
		string Email,
		string? Avatar,
		List<LibraryProviderResponseDto> ConnectedLibraryProviders
	);
	
	private static async Task<Results<Ok<Output>, UnauthorizedHttpResult>> HandleAsync(
		[FromServices] IGetUserService getUserService
	)
	{
		try
		{
			var getServiceResponse = await getUserService.Handle();

			return TypedResults.Ok(new Output
			(
				UserId: getServiceResponse.UserId,
				FirstName: getServiceResponse.FirstName,
				LastName: getServiceResponse.LastName,
				UserName: getServiceResponse.UserName,
				Email: getServiceResponse.Email,
				Avatar: getServiceResponse.Avatar,
				ConnectedLibraryProviders: getServiceResponse.ConnectedLibraryProviders
			));
		}
		catch (UnauthorizedAccessException e)
		{
			return TypedResults.Unauthorized();
		}
	}
}