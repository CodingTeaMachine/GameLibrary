using API.Data.Converters;
using API.Domain.Storefront.Models.Dto;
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
		List<StorefrontResponseDto> ConnectedStorefronts
	);
	
	private static async Task<Results<Ok<Output>, UnauthorizedHttpResult>> HandleAsync(
		[FromServices] IGetUserService getUserService
	)
	{
		try
		{
			var user = await getUserService.Handle();

			return TypedResults.Ok(new Output
			(
				UserId: user.UserId,
				FirstName: user.FirstName,
				LastName: user.LastName,
				UserName: user.UserName,
				Email: user.Email,
				Avatar: user.Avatar,
				ConnectedStorefronts: user.ConnectedStorefronts
			));
		}
		catch (UnauthorizedAccessException)
		{
			return TypedResults.Unauthorized();
		}
	}
}