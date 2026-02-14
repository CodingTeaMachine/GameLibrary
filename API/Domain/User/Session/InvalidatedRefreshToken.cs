using System.ComponentModel.DataAnnotations;
using API.Domain.User.Detail;
using Microsoft.AspNetCore.Identity;

namespace API.Domain.User.Session;

public class InvalidatedRefreshToken
{
    public int Id { get; set; }

    [Required]
    [MaxLength(1024)]
    public required string RefreshToken { get; set; }

    [Required]
    [MaxLength(256)]
    public required string UserId { get; set; }

    public ApplicationUser.Models.ApplicationUser User { get; set; } = null!;

    [Required]
    public required DateTime InvalidatedAt { get; set; }
}