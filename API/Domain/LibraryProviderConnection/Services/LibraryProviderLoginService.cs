using API.Data;
using API.Domain.LibraryProviderConnection.Models;

namespace API.Domain.LibraryProviderConnection.Services;

public class LibraryProviderLoginService(
    GameLibraryDbContext context, 
    GenericRepository<Models.LibraryProviderConnection> repository, 
    ILogger<LibraryProviderLoginService> logger
    )
    : ILibraryProviderLoginService
{
    public async Task CreateAsync(Models.LibraryProviderConnection libraryProviderConnection)
    {
        logger.LogInformation("Saving library provider login for user: {UserId}", libraryProviderConnection.UserId);
        var result = await repository.InsertAsync(libraryProviderConnection);
        await context.SaveChangesAsync();
        logger.LogInformation("Saved library provider login for user: {UserId} with id: {CreatedProviderLogin}", libraryProviderConnection.UserId, result.Entity.Id);
    }
}