using System.ComponentModel.DataAnnotations;
using API.Data.DatabaseConstraints;

namespace API.Domain.User.Detail.Models;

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

    public ApplicationUser.Models.ApplicationUser User { get; set; } = null!;

    public DateTime? DeletedAt { get; set; }

    public bool IsDeleted { get; set; }
}