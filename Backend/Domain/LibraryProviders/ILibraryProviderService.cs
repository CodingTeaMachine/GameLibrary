namespace Backend.Domain.LibraryProviders;

public interface ILibraryProviderService
{
    public List<LibraryProvider> GetAllForUser(string userId);

}