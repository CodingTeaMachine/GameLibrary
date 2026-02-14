using API.Data.Converters;
using API.Domain.User.ApplicationUser.Services;
using API.Domain.User.Detail.Services;
using API.Domain.User.Session.Dto;
using Microsoft.AspNetCore.Mvc;

namespace API.Domain.User.Session.Services;

public class GetUserService(
	[FromServices] IUserDetailService userDetailService,
	[FromServices] IApplicationUserService applicationUserService,
	[FromServices] ISessionService sessionService,
	[FromServices] ILogger<GetUserService> logger
	) : IGetUserService
{
	public async Task<GetUserResponse> Handle()
	{
		var user = await sessionService.GetCurrentUserAsync();

		if (user == null)
		{
			logger.LogWarning("User is not logged in");
			throw new UnauthorizedAccessException("User is not logged in");
		}
		
		var userDetail = await userDetailService.GetAsync(user.Id);
		
		if (userDetail == null)
		{
			logger.LogWarning("User detail is not found for user: {UserId}", user.Id);
			throw new UnauthorizedAccessException("User is not logged in");
		}
		
		var connectedLibraryProviders =
			(await applicationUserService.GetConnectedLibraryProviders(user.Id))
			.Select(LibraryProviderToDtoConverter.Convert)
			.ToList();

		return new GetUserResponse
		{
			UserId = user.Id,
			FirstName= userDetail.FirstName,
			LastName= userDetail.LastName,
			UserName= userDetail.UserName,
			Email= user.Email!,
			Avatar= null, //TODO: Add avatar support,
			ConnectedLibraryProviders= connectedLibraryProviders
		};
	}
}