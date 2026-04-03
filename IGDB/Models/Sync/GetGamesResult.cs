using IGDB.Models.IgdbEntities;

namespace IGDB.Models.Sync;

public class GetGamesResult
{
	public IEnumerable<ExternalGame> FoundGames { get; set; } = [];
	public IEnumerable<string> FoundGameIds { get; set; } = [];
	public IEnumerable<string> NotFoundGameIds { get; set; } = [];
}