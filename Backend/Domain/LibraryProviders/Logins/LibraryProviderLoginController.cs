using Backend.Domain.LibraryProviders.Logins.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.LibraryProviders.Logins;

[ApiController]
[Route("api/[controller]")]
public class LibraryProviderLoginController : ControllerBase
{
    [HttpPost("Login")]
    [Authorize]
    public async Task<IActionResult> Login(
        [FromBody] LibraryProviderLoginRequest request,
        [FromServices] ILibraryProviderLoginService service
    )
    {
        var login = new LibraryProviderLogin
        {
            UserId = request.UserId,
            LibraryProviderId = request.LibraryProviderId,
            ExpiresAt = request.ExpiresAt,
            AccessToken = request.AccessToken,
            RefreshToken = request.RefreshToken,
            CreatedAt = DateTime.UtcNow,
        };

        await service.CreateAsync(login);

        return Ok();
    }
}