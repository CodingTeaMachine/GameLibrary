using System.ComponentModel.DataAnnotations;
using Backend.Domain.User;
using Backend.Domain.User.ApplicationUser;

namespace Backend.Domain.LibraryProviders;

public class LibraryProvider
{
    public int Id { get; set; }
    
    [MaxLength(255)]
    [Required]
    public required string Name { get; set; }
    
    public ICollection<ApplicationUser> Users { get; set; } = [];
}