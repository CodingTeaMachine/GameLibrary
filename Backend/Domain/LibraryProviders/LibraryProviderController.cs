using Backend.Data.Converters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Domain.LibraryProviders;

[ApiController]
[Route("api/[controller]")]
public class LibraryProviderController : ControllerBase
{
    [HttpGet("List")]
    [Authorize]
    [ProducesResponseType(typeof(List<LibraryProviderResponseDTO>), StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromServices] ILibraryProviderService service)
    {
        var libraryProviders = (await service.ListAsync())
            .Select(LibraryProviderToDtoConverter.Convert)
            .ToList();
        
        return Ok(libraryProviders);
    }
}