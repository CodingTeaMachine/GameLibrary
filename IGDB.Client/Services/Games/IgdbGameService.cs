using IGDB.Client.Client;
using IGDB.Client.Client.Filters;
using IGDB.Client.Client.Sorting;
using IGDB.Client.Fields.Game;
using IGDB.Client.Models.Helpers;
using IGDB.Client.Models.IgdbEntities;
using IGDB.Client.Models.Sync;

namespace IGDB.Client.Services.Games;

public class IgdbGameService(IIgdbClient igdbClient) : IIgdbGameService
{
	private static string[] GameSyncFields => new GameSyncFields().Fields;

	private static string[] GameExternalGameSourceFields => new GameExternalGameSourceFields().Fields;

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