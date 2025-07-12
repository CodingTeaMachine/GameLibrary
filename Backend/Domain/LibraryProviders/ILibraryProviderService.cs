namespace Backend.Domain.LibraryProviders;

public interface ILibraryProviderService
{
    public Task<List<LibraryProvider>> ListAsync();
}