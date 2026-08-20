using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Services.Sync.Pipe;

public class SyncContext
{
	public string UserId { get; set; }
	public long StorefrontId { get; init; }
	public ISyncStorefrontHandler StorefrontHandler { get; set; } = null!;
	public StorefrontGameListOutput GamesFromStorefront { get; set; } = null!;
	public List<GameFromStorefrontIdentifier> UnsyncedGames { get; set; } = [];
	public List<GameFromStorefrontIdentifier> IgdbNotFoundGameIdentifiers { get; set; } = [];
	public List<OutsideGameMapResult> GamesToSave { get; set; } = [];
}