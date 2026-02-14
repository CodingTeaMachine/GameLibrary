using API.Data;

namespace API.Domain.LibraryProvider.Services;

public class LibraryProviderService(GenericRepository<Models.LibraryProvider> repository) : ILibraryProviderService
{
    public Task<List<Models.LibraryProvider>> ListAsync()
    {
        return repository.ListAsync();
    }
}