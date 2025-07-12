namespace Backend.Domain.LibraryProviders.Logins.Dto;

public class LibraryProviderLoginRequest
{
    public required string UserId { get; set; }
    
    public int LibraryProviderId { get; set; }
    
    public required string AccessToken { get; set; }
    
    public string? RefreshToken { get; set; }
    
    public DateTime? ExpiresAt { get; set; }
}