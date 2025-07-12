using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Data.DatabaseConstraints;
using Backend.Domain.User.ApplicationUser;

namespace Backend.Domain.LibraryProviders.Logins;

public class LibraryProviderLogin : ISoftDelete
{
    public int Id { get; set; }

    [MaxLength(1024)]
    public string? AccessToken { get; set; }

    [MaxLength(1024)]
    public string? RefreshToken { get; set; }
    
    public DateTime CreatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public DateTime? DeletedAt { get; set; }
    
    public bool IsDeleted { get; set; }

    [MaxLength(256)]
    public required string UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int LibraryProviderId { get; set; }

    [ForeignKey(nameof(LibraryProviderId))]
    public LibraryProvider LibraryProvider { get; set; } = null!;
}