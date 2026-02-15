using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Data.BaseDbEntities;
using API.Domain.User.ApplicationUser.Models;

namespace API.Domain.StorefrontConnection.Models;

public class StorefrontConnection : BaseEntity
{
    [MaxLength(1024)]
    [Required]
    public required string Token { get; set; }
    
    [MaxLength(256)]
    public required string UserId { get; set; }

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int StorefrontId { get; set; }

    [ForeignKey(nameof(StorefrontId))]
    public Storefront.Models.Storefront Storefront { get; set; } = null!;
}