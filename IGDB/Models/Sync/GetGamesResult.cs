using IGDB.Models.IgdbEntities;

namespace IGDB.Models.Sync;

public class GetGamesResult
{
	public IEnumerable<ExternalGame> FoundGames { get; set; }
	public IEnumerable<long> FoundGameIds { get; set; }
	public IEnumerable<long> NotFoundGameIds { get; set; }
}