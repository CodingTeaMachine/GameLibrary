using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Data.DatabaseConstraints;
using Backend.Domain.User.ApplicationUser;

namespace Backend.Domain.LibraryProviders.Logins;

public class LibraryProviderLogin : IDbRecord, ISoftDelete
{
    public int Id { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(1024)]
    [Required]
    public required string Token { get; set; }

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