using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Models.Sync;

public record IgdbGetGamesOutput
{
	public IEnumerable<OutsideGameMapResult> FoundGames { get; set; } = [];
	public IEnumerable<GameFromStorefrontIdentifier> FoundGameIdentifiers { get; set; } = [];
	public IEnumerable<GameFromStorefrontIdentifier> NotFoundGameIdentifiers { get; set; } = [];
}