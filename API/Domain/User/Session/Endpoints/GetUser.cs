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
		[FromServices] IUserDetailService userDetailService,
		[FromServices] IApplicationUserService applicationUserService,
		[FromServices] ISessionService sessionService,
		[FromServices] ILogger logger
	)
	{
		var user = await sessionService.GetCurrentUserAsync();

		if (user == null)
		{
			logger.LogWarning("User is not logged in");
			return TypedResults.Unauthorized();
		}

		var userDetail = await userDetailService.GetAsync(user.Id);

		if (userDetail == null)
		{
			logger.LogWarning("User detail is not found for user: {UserId}", user.Id);
			return TypedResults.Unauthorized();
		}

		var connectedLibraryProviders =
			(await applicationUserService.GetConnectedLibraryProviders(user.Id))
			.Select(LibraryProviderToDtoConverter.Convert)
			.ToList();

		var response = new Output
		(
			UserId: user.Id,
			FirstName: userDetail.FirstName,
			LastName: userDetail.LastName,
			UserName: userDetail.UserName,
			Email: user.Email!,
			Avatar: null, //TODO: Add avatar support,
			ConnectedLibraryProviders: connectedLibraryProviders
		);

		return TypedResults.Ok(response);
	}
}