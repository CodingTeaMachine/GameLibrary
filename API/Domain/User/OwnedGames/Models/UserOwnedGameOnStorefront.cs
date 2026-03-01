using System.ComponentModel.DataAnnotations.Schema;
using DbCommon.BaseModels;

namespace API.Domain.User.OwnedGames.Models;

public class UserOwnedGameOnStorefront : BaseEntity
{
	public required string UserId { get; set; }
	public long GameId { get; set; }
	public long StorefrontId { get; set; }

	[ForeignKey(nameof(UserId))]
	public ApplicationUser.Models.ApplicationUser User { get; set; } = null!;

	[ForeignKey(nameof(GameId))]
	public Game.Models.Game Game { get; set; } = null!;

	[ForeignKey(nameof(StorefrontId))]
	public Storefront.Models.Storefront Storefront { get; set; } = null!;
}