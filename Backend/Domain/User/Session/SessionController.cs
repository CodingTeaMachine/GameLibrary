using Backend.Domain.User.Detail;
using Backend.Domain.User.Session.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.User.Session;

[ApiController]
[Route("api/[controller]")]
public class SessionController(ISessionService sessionService, IUserDetailService userDetailService) : ControllerBase
{

    [HttpGet("User")]
    [Authorize]
    [ProducesResponseType(typeof(SessionGetUserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetUser()
    {
        var user = await sessionService.GetCurrentUserAsync();
        
        if(user == null)
            return Unauthorized();

        var userDetail = await userDetailService.GetAsync(user.Id);

        if (userDetail == null)
            return Unauthorized();
        
        var response = new SessionGetUserResponse
        {
            UserId = user.Id,
            FirstName = userDetail.FirstName,
            LastName = userDetail.LastName,
            UserName = userDetail.UserName,
            Email = user.Email!,
            Avatar = null //TODO: Add avatar support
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