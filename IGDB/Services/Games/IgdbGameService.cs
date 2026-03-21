using IGDB.Client;
using IGDB.Client.Filters;
using IGDB.Models.ConstantTables;
using IGDB.Models.Helpers;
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
	
	public async Task<GetGamesResult> GetGamesAsync(List<string> gameIds, long storefrontId)
	{
		var queryBuilders = new List<IIgdbQueryBuilder>();
		
		foreach (var steamGameIdChunk in gameIds.Chunk(IgdbDefaults.IgdbMaxEntityLimit))
		{
			var igdbQueryBuilder = new IgdbQueryBuilder<ExternalGame>()
				.SetFields(GameSyncFields)
				.AddFilter(new ListFilter<ExternalGame, string>(eg => eg.Uid, QueryType.InOr, steamGameIdChunk))
				.AddFilter(new ScalarFilter<ExternalGame, long>(eg => eg.ExternalGameSource, QueryType.Equal, storefrontId))
				.SetLimit(steamGameIdChunk.Length);

			queryBuilders.AddRange(igdbQueryBuilder);
		}
		
		List<ExternalGame> igdbResults = (await igdbClient.ChunkedQueryAsync<ExternalGame>(queryBuilders)).ToList();
		IEnumerable<string> foundGameIds = igdbResults.Select(g => g.Uid!);
		IEnumerable<string> notFoundGameIds = gameIds.Where(gId => !foundGameIds.Contains(gId));


		return new GetGamesResult
		{
			FoundGames = igdbResults,
			FoundGameIds = foundGameIds,
			NotFoundGameIds = notFoundGameIds
		};
	}

	public Task<Stream> GetCoverImageAsync(string imageId)
	{
		return igdbClient.GetImageStreamAsync(imageId, ImageSizeConst.CoverBig);
	}
}