namespace Backend.Domain.LibraryProviders.Logins;

public interface ILibraryProviderLoginService
{
    public Task<LibraryProviderLogin> CreateAsync(LibraryProviderLogin libraryProviderLogin);
    public Task<List<LibraryProvider>> GetLoginProvidersForUser(string userId);
}