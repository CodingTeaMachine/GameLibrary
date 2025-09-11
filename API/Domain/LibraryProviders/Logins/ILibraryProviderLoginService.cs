namespace Backend.Domain.LibraryProviders.Logins;

public interface ILibraryProviderLoginService
{
    public Task CreateAsync(LibraryProviderLogin libraryProviderLogin);

}