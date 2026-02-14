namespace API.Domain.LibraryProvider.Services;

public interface ILibraryProviderService
{
    public Task<List<Models.LibraryProvider>> ListAsync();
}