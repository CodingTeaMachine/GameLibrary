using IGDB.Client;
using IGDB.Client.Filters;
using IGDB.Client.Sorting;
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
		"game.screenshots.image_id",
		"game.involved_companies.developer", "game.involved_companies.publisher", "game.involved_companies.supporting",
		"game.involved_companies.porting",
		"game.involved_companies.company.name", "game.involved_companies.company.slug",
		"game.involved_companies.company.websites.trusted", "game.involved_companies.company.websites.type.id",
		"game.involved_companies.company.websites.url",
		"game.franchise.name", "game.franchise.slug",
		"game.age_ratings.id", "game.age_ratings.synopsis",
		"game.age_ratings.organization.id",
		"game.age_ratings.rating_category.id",
		"game.age_ratings.rating_content_descriptions.id",
		"game.websites.id", "game.websites.url", "game.websites.trusted", "game.websites.type.id",
		"external_game_source.id"
	];

	private static readonly string[] GameExternalGameSourceFields =
	[
		"uid",
		"game.id",
		"external_game_source.id"
	];

	public async Task<GetGamesResult> GetGamesAsync(List<string> outsideGameIdList, long gameSrouceId)
	{
		var queryBuilders = new List<IIgdbQueryBuilder>();

		foreach (var gameIdChunk in outsideGameIdList.Chunk(IgdbDefaults.IgdbMaxEntityLimit))
		{
			var igdbQueryBuilder = new IgdbQueryBuilder<ExternalGame>()
				.SetFields(GameSyncFields)
				.AddFilter(new ListFilter<ExternalGame, string>(eg => eg.Uid, QueryType.InOr, gameIdChunk))
				.AddFilter(new ScalarFilter<ExternalGame, long>(eg => eg.ExternalGameSource, QueryType.Equal,
					gameSrouceId))
				.SetLimit(gameIdChunk.Length);

			queryBuilders.AddRange(igdbQueryBuilder);
		}

		List<ExternalGame> igdbResults = (await igdbClient.ChunkedQueryAsync<ExternalGame>(queryBuilders))
			.DistinctBy(x => x.Game!.Id).ToList();
		IEnumerable<string> foundGameIds = igdbResults.Select(g => g.Uid!);
		IEnumerable<string> notFoundGameIds = outsideGameIdList.Where(gId => !foundGameIds.Contains(gId));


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

	public async Task<List<GameWithExternalSources>> GetGameSourcesAsync(List<long> gameIdList)
	{
		var queryBuilders = new List<IIgdbQueryBuilder>();

		foreach (var gameIdChunk in gameIdList.Chunk((int)Math.Ceiling(IgdbDefaults.IgdbMaxEntityLimit / 15f)))
		{
			var igdbQueryBuilder = new IgdbQueryBuilder<ExternalGame>()
				.SetFields(GameExternalGameSourceFields)
				.AddFilter(new ListFilter<ExternalGame, long>(eg => eg.Game, QueryType.InOr, gameIdChunk))
				.SetOrderBy(new SortExpression("created_at", SortDirection.Descending))
				.SetLimit(IgdbDefaults.IgdbMaxEntityLimit);

			queryBuilders.AddRange(igdbQueryBuilder);
		}

		List<ExternalGame> igdbResults = (await igdbClient.ChunkedQueryAsync<ExternalGame>(queryBuilders)).ToList();

		return igdbResults
			.GroupBy(eg => eg.Game!.Id)
			.Select(g => new GameWithExternalSources
			{
				GameId = g.First().Game!.Id,
				ExternalSourceList = g.Select(eg => new GameExternalGameSource
					{
						GameSourceId = eg.ExternalGameSource!.Id,
						Uid = eg.Uid!,
					})
					.ToList()
			}).ToList();
	}
}