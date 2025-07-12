using System.ComponentModel.DataAnnotations;
using Backend.Data.DatabaseConstraints;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User.ApplicationUser;

namespace Backend.Domain.LibraryProviders;

public class LibraryProvider : ISoftDelete
{
    public int Id { get; set; }

    [MaxLength(255)] [Required] public required string Name { get; set; }
    
    public ICollection<LibraryProviderLogin> LibraryProviderLogins { get; set; } = [];
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}