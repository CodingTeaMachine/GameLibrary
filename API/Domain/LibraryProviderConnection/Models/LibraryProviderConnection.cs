using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Data.DatabaseConstraints;
using API.Domain.User.ApplicationUser;
using API.Domain.User.ApplicationUser.Models;

namespace API.Domain.LibraryProviderConnection.Models;

public class LibraryProviderConnection : BaseEntity
{
    [MaxLength(1024)]
    [Required]
    public required string Token { get; set; }
    
    [MaxLength(256)]
    public required string UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int LibraryProviderId { get; set; }

    [ForeignKey(nameof(LibraryProviderId))]
    public LibraryProvider.Models.LibraryProvider LibraryProvider { get; set; } = null!;
}