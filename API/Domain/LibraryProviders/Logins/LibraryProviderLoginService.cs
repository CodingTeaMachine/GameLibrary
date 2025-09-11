using Backend.Data;

namespace Backend.Domain.LibraryProviders.Logins;

public class LibraryProviderLoginService(GameLibraryDbContext context, GenericRepository<LibraryProviderLogin> repository, ILogger<LibraryProviderLoginService> logger)
    : ILibraryProviderLoginService
{
    public async Task CreateAsync(LibraryProviderLogin libraryProviderLogin)
    {
        logger.LogInformation("Saving library provider login for user: {UserId}", libraryProviderLogin.UserId);
        var result = await repository.InsertAsync(libraryProviderLogin);
        await context.SaveChangesAsync();
        logger.LogInformation("Saved library provider login for user: {UserId} with id: {CreatedProviderLogin}", libraryProviderLogin.UserId, result.Entity.Id);
    }
}