using DbCommon.BaseModels;

namespace API.Domain.GameSource.Models;

public class GameSource : BaseEntity
{
	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;

	public GameSourceType SourceType { get; set; }

	public long? StorefrontId { get; set; }
	public Storefront.Models.Storefront? Storefront { get; set; }
}