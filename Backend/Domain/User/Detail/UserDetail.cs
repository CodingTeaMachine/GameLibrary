using System.ComponentModel.DataAnnotations;
using Backend.Data.DatabaseConstraints;
using Microsoft.AspNetCore.Identity;

namespace Backend.Domain.User.Detail;

public class UserDetail : ISoftDelete
{
    public int Id { get; set; }

    [MaxLength(256)]
    public string? FirstName { get; set; }

    [MaxLength(256)]
    public string? LastName { get; set; }

    [Required]
    [MaxLength(256)]
    public required string UserName { get; set; }

    public DateTime RegisteredAt { get; set; }

    [MaxLength(256)]
    public required string UserId { get; set; }

    public ApplicationUser.ApplicationUser User { get; set; } = null!;

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}