using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.Detail;

public class UserDetail
{
    [Key]
    [MaxLength(256)]
    public required string UserId { get; set; }
    
    [MaxLength(256)]
    public string? FirstName { get; set; }
    
    [MaxLength(256)]
    public string? LastName { get; set; }
    
    [Required]
    [MaxLength(256)]
    public required string UserName { get; set; }
    
    public DateTime RegisteredAt { get; set; }

    public IdentityUser User { get; set; } = null!;
}