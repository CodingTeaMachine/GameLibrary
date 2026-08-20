using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.Sync;

public class GetGamesResult
{
	public IEnumerable<ExternalGame> FoundGames { get; set; } = [];
	public IEnumerable<GameFromStorefrontIdentifier> FoundGameIdentifiers { get; set; } = [];
	public IEnumerable<GameFromStorefrontIdentifier> NotFoundGamesIdentifiers { get; set; } = [];
}