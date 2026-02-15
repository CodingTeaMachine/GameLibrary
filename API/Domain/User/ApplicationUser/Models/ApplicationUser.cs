using System.ComponentModel.DataAnnotations;
using API.Data.BaseDbEntities;
using API.Domain.StorefrontConnection.Models;
using API.Domain.User.Detail;
using API.Domain.User.Detail.Models;
using API.Domain.User.Session;
using Microsoft.AspNetCore.Identity;

namespace API.Domain.User.ApplicationUser.Models;

public class ApplicationUser : IdentityUser, ISoftDelete
{
    [MaxLength(256)]
    public int? UserDetailId { get; set; }

    public UserDetail? UserDetail { get; set; }
    public ICollection<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; } = [];
    public ICollection<StorefrontConnection.Models.StorefrontConnection> StorefrontConnections { get; set; } = [];
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}