using API.Domain.LibraryProviderConnection.Models;

namespace API.Domain.LibraryProviderConnection.Services;

public interface ILibraryProviderLoginService
{
    public Task CreateAsync(Models.LibraryProviderConnection libraryProviderConnection);

}