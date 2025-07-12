using Backend.Data.Converters;
using Backend.Domain.LibraryProviders;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.User.Session;

[ApiController]
[Route("api/[controller]")]
public class SessionController(
    ISessionService sessionService,
    ILogger<SessionController> logger
    ) : ControllerBase
{
    
    [HttpGet("User")]
    [Authorize]
    [ProducesResponseType(typeof(SessionGetUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUser(
        [FromServices] IUserDetailService userDetailService,
        [FromServices] ILibraryProviderLoginService libraryProviderLoginService
        )
    {
        var user = await sessionService.GetCurrentUserAsync();

        if (user == null)
        {
            logger.LogWarning("User is not logged in");
            return Unauthorized();
        }

        var userDetail = await userDetailService.GetAsync(user.Id);

        if (userDetail == null)
        {
            logger.LogWarning("User detail is not found for user: {UserId}", user.Id);   
            return Unauthorized();
        }
        
        var connectedLibraryProviders = 
            (await libraryProviderLoginService.GetLoginProvidersForUser(user.Id))
            .Select(LibraryProviderToDtoConverter.Convert)
            .ToList();
        
        var response = new SessionGetUserResponse
        {
            UserId = user.Id,
            FirstName = userDetail.FirstName,
            LastName = userDetail.LastName,
            UserName = userDetail.UserName,
            Email = user.Email!,
            Avatar = null, //TODO: Add avatar support,
            ConnectedLibraryProviders = connectedLibraryProviders
        };
        
        return Ok(response);
    }
    
    /// <summary>
    /// Puts the refresh token in the database, so it cannot be used again.
    /// </summary>
    /// <returns></returns>
    [HttpPost("Logout")]
    [Authorize]
    public async Task<IActionResult> Logout(LogoutRequest request)
    {
        await sessionService.InvalidateRefreshTokenAsync(request.RefreshToken);
        
        return Ok();
    }
    
    
}