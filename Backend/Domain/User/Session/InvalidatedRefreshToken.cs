using System.ComponentModel.DataAnnotations;
using Backend.Domain.User.Detail;
using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.Session;

public class InvalidatedRefreshToken
{
    public int Id { get; set; }
    
    [Required]
    public required string RefreshToken { get; set; }
    
    [Required]
    [MaxLength(256)]
    public required string UserId { get; set; }
    
    public ApplicationUser.ApplicationUser User { get; set; } = null!;
    
    [Required]
    public required DateTime InvalidatedAt { get; set; }
}