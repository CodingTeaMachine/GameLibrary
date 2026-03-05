using API.Domain.User.Detail.Models;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.Session;
using DbCommon.BaseModels;
using Microsoft.AspNetCore.Identity;

namespace API.Domain.User.ApplicationUser.Models;

public class ApplicationUser : IdentityUser, ISoftDelete
{
    public UserDetail? UserDetail { get; set; }
    public ICollection<InvalidatedRefreshToken> InvalidatedRefreshTokens { get; set; } = [];
    public ICollection<StorefrontConnection.Models.StorefrontConnection> StorefrontConnections { get; set; } = [];
    public ICollection<UserOwnedGameOnStorefront> OwnedGameOnStorefronts { get; set; } = [];
    
    public ICollection<SyncLibraryEvent.Models.SyncLibraryEvent> SyncLibraryEvents { get; set; } = [];
    
    public DateTime? DeletedAt { get; set; }
    public bool IsDeleted { get; set; }
}