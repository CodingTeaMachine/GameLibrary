using System.ComponentModel.DataAnnotations;
using Backend.Data.DatabaseConstraints;
using Backend.Domain.LibraryProviders;
using Backend.Domain.LibraryProviders.Logins;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;
using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.ApplicationUser;

public class ApplicationUser : IdentityUser, ISoftDelete
{
    [MaxLength(256)] 
    public int? UserDetailId { get; set; }
    public UserDetail? UserDetail { get; set; }
    public ICollection<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; } = [];
    public ICollection<LibraryProviderLogin> LibraryProviderLogins { get; set; } = [];
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}