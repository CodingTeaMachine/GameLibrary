namespace API.Domain.Game.Models;

public sealed class StorefrontGameListOutput
{
	public int GameCount { get; set; }
	
	public List<string> GameIds { get; set; } = [];
	public long StorefrontId { get; set; }
}