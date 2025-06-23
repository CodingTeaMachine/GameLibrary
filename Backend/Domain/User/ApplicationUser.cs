using System.ComponentModel.DataAnnotations;
using Backend.Domain.User.Detail;
using Backend.Domain.User.Session;
using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User;

public class ApplicationUser : IdentityUser
{
    [MaxLength(256)] 
    public int? UserDetailId { get; set; }

    public UserDetail? UserDetail { get; set; }

    public List<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; } = [];
}