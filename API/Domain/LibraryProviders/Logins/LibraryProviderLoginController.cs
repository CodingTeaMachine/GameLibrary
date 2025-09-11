using Backend.Domain.LibraryProviders.Logins.Dto;
using Backend.Domain.User.Session;
using Backend.Exceptions.HttpError;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.LibraryProviders.Logins;

[ApiController]
[Route("api/[controller]")]
public class LibraryProviderLoginController : ControllerBase
{
    [HttpPost("SetLogin")]
    [Authorize]
    public async Task<IActionResult> SetLogin(
        [FromBody] LibraryProviderLoginRequest request,
        [FromServices] ILibraryProviderLoginService service,
        [FromServices] ISessionService sessionService,
        ILogger<LibraryProviderLoginController> logger)
    {
        var user = await sessionService.GetCurrentUserAsync();
        
        var login = new LibraryProviderLogin
        {
            UserId = user!.Id,
            LibraryProviderId = request.LibraryProviderId,
            Token = request.Token
        };
        
        logger.LogInformation("Saving library provider login");
        
        await service.CreateAsync(login);

        return Ok();
    }
}