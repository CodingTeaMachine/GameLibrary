using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Models;

public sealed class StorefrontGameListOutput
{
	public int GameCount { get; set; }

	public List<GameFromStorefrontIdentifier> GamesFromStorefront { get; set; } = [];
	public long StorefrontId { get; set; }
}