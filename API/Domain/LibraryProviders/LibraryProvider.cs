using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Backend.Data.DatabaseConstraints;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User.ApplicationUser;

namespace Backend.Domain.LibraryProviders;

public class LibraryProvider : IDbRecord, ISoftDelete
{
    public int Id { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    [MaxLength(255)] [Required] public required string Name { get; set; }

    public ICollection<LibraryProviderLogin> LibraryProviderLogins { get; set; } = [];
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}