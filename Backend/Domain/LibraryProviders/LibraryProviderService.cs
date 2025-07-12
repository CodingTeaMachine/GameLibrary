using Backend.Data;

namespace Backend.Domain.LibraryProviders;

public class LibraryProviderService(GenericRepository<LibraryProvider> repository) : ILibraryProviderService
{
    public Task<List<LibraryProvider>> ListAsync()
    {
        return repository.ListAsync();
    }
}