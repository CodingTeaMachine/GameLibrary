using System.ComponentModel.DataAnnotations;
using API.Domain.User.Detail.Models;
using API.Domain.User.Session;
using DbCommon.BaseModels;
using Microsoft.AspNetCore.Identity;

namespace API.Domain.User.ApplicationUser.Models;

public class ApplicationUser : IdentityUser, ISoftDelete
{
    [MaxLength(256)]
    public long? UserDetailId { get; set; }
    public UserDetail? UserDetail { get; set; }
    public ICollection<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; } = [];
    public ICollection<StorefrontConnection.Models.StorefrontConnection> StorefrontConnections { get; set; } = [];
    
    public List<Game.Models.Game> Games { get; set; } = [];
    
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}