using Backend.Data;

namespace Backend.Domain.LibraryProviders.Logins;

public class LibraryProviderLoginService(GenericRepository<LibraryProviderLogin> repository)
    : ILibraryProviderLoginService
{
    public async Task<LibraryProviderLogin> CreateAsync(LibraryProviderLogin libraryProviderLogin)
    {
        var result = await repository.InsertAsync(libraryProviderLogin);

        return result.Entity;
    }

    public async Task<List<LibraryProvider>> GetLoginProvidersForUser(string userId)
    {
        return (await repository.ListAsync(filter: u => u.UserId == userId))
            .Select(lpl => lpl.LibraryProvider)
            .ToList();
    }
}