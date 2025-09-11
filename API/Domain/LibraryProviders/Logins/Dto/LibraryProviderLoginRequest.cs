namespace Backend.Domain.LibraryProviders.Logins.Dto;

public class LibraryProviderLoginRequest
{
    public int LibraryProviderId { get; set; }
    
    public required string Token { get; set; }
}