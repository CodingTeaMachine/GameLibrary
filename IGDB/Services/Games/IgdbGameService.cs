using IGDB.Client;
using IGDB.Client.Filters;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;
using IGDB.Models.Sync;

namespace IGDB.Services.Games;

public class IgdbGameService(IIgdbClient igdbClient) : IIgdbGameService
{
	
	private static readonly string[] GameSyncFields =
	[
		"uid",
		"game.name", "game.first_release_date", "game.slug", "game.storyline", "game.summary",
		"game.game_type.id",
		"game.cover.image_id",
		"game.genres.id",
		"game.language_supports.language.id", "game.language_supports.language_support_type.id",
		"game.themes.id",
		"game.screenshots.image_id"
	];
	
	public async Task<GetGamesResult> GetGamesAsync(IEnumerable<long> gameIds)
	{
		var gameIdArray = gameIds as long[] ?? gameIds.ToArray();
		var queryBuilders = new List<IIgdbQueryBuilder>();
		
		foreach (var steamGameIdChunk in gameIdArray.Chunk(IgdbDefaults.IgdbMaxEntityLimit))
		{
			var igdbQueryBuilder = new IgdbQueryBuilder<ExternalGame>()
				.SetFields(GameSyncFields)
				.AddFilter(new ListFilter<ExternalGame, long>(eg => eg.Uid, QueryType.InOr, steamGameIdChunk))
				.AddFilter(new ScalarFilter<ExternalGame, long>(eg => eg.ExternalGameSource, QueryType.Equal,
					ExternalGameSourceConst.Steam.Id))
				.SetLimit(steamGameIdChunk.Length);

			queryBuilders.AddRange(igdbQueryBuilder);
		}
		
		List<ExternalGame> igdbResults = (await igdbClient.ChunkedQueryAsync<ExternalGame>(queryBuilders)).ToList();
		IEnumerable<long> foundGameIds = igdbResults.Select(g => long.Parse(g.Uid!));
		IEnumerable<long> notFoundGameIds = gameIdArray.Where(gId => !foundGameIds.Contains(gId));


		return new GetGamesResult
		{
			FoundGames = igdbResults,
			FoundGameIds = foundGameIds,
			NotFoundGameIds = notFoundGameIds
		};
	}
	
}