using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Data.DatabaseConstraints;
using API.Domain.User.ApplicationUser;
using API.Domain.User.ApplicationUser.Models;

namespace API.Domain.LibraryProviderConnection.Models;

public class LibraryProviderConnection : IDbRecord, ISoftDelete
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
    public LibraryProvider.Models.LibraryProvider LibraryProvider { get; set; } = null!;
}