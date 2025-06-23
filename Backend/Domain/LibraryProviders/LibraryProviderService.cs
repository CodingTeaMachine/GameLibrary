using Backend.Data;

namespace Backend.Domain.LibraryProviders;

public class LibraryProviderService(GameLibraryDbContext dbContext) : ILibraryProviderService
{
    public List<LibraryProvider> GetAllForUser(string userId)
    {
        var libraryProviders = dbContext
            .Users
            .Where(u => u.Id == userId)
            .SelectMany(u => u.ConnectedLibraryProviders);

        return libraryProviders.ToList();
    }
}