using Backend.Domain.User.Auth.Dto;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.User.Auth;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    public AuthController(IAuthService service)
    {
        _service = service;
    }

    [HttpPost("Register")]
    public async Task<IActionResult> Register([FromBody] RegistrationDto dto)
    {
        await _service.Register(dto);
        return Ok();
    }
}