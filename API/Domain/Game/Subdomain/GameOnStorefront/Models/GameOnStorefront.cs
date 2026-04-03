using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;

namespace API.Domain.Game.Subdomain.GameOnStorefront.Models;

public class GameOnStorefront : BaseEntity
{
	[MaxLength(255)]
	public required string StorefrontGameId { get; set; }
	
	public long StorefrontId { get; set; }
	public Storefront.Models.Storefront Storefront { get; set; } = null!;
	
	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;
}