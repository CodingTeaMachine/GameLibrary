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

	public async Task<GetGamesResult> GetGamesAsync(List<GameFromStorefrontIdentifier> outsideGames, long gameSrouceId)
	{
		var queryBuilders = new List<IIgdbQueryBuilder>();
		Dictionary<string, string> cleansedGameNames = new(StringComparer.OrdinalIgnoreCase);

		foreach (var gameIdChunk in outsideGames.Chunk(IgdbDefaults.IgdbMaxEntityLimit))
		{
			Dictionary<string, string> chunkCleansedNames =
				CleanseGameNames(gameIdChunk.Select(g => g.GameName).ToList());
			foreach (var kvp in chunkCleansedNames)
			{
				cleansedGameNames[kvp.Key] = kvp.Value;
			}

			var filterGroup = new FilterGroup(LogicalOperator.Or)
				.Add(Filter<ExternalGame>.In(eg => eg.Uid, gameIdChunk.Select(g => g.GameId)))
				.Add(Filter<ExternalGame>.In(eg => eg.Game!.Name, chunkCleansedNames.Values));


			//		.Add(Filter<ExternalGame>.In(eg => eg.Name, chunkCleansedNames.Keys))
			//			.Add(Filter<ExternalGame>.In("game.alternative_names.name", chunkCleansedNames.Values));

			var igdbQueryBuilder = new IgdbQueryBuilder<ExternalGame>()
				.SetFields(GameSyncFields)
				.AddFilter(filterGroup)
				.AddFilter(Filter<ExternalGame>.Equal(eg => eg.ExternalGameSource, gameSrouceId))
				.SetLimit(gameIdChunk.Length);
			queryBuilders.Add(igdbQueryBuilder);
		}

		List<ExternalGame> igdbResults = (await igdbClient.ChunkedQueryAsync<ExternalGame>(queryBuilders))
			.DistinctBy(x => x.Game!.Id).ToList();

		bool IsFound(GameFromStorefrontIdentifier g)
		{
			string cleansedName = cleansedGameNames.TryGetValue(g.GameName, out var cleansed) ? cleansed : g.GameName;
			return igdbResults.Any(r =>
				string.Equals(r.Uid, g.GameId, StringComparison.OrdinalIgnoreCase)
				|| string.Equals(r.Game?.Name, cleansedName, StringComparison.OrdinalIgnoreCase));
			//string.Equals(r.Name, g.GameName, StringComparison.OrdinalIgnoreCase) ||
			//(r.Game?.AlternativeNames?.Any(an => string.Equals(an.Name, cleansedName, StringComparison.OrdinalIgnoreCase)) ?? false));
		}

		IEnumerable<GameFromStorefrontIdentifier> foundGameIdentifiers = outsideGames.Where(IsFound);
		IEnumerable<GameFromStorefrontIdentifier> notFoundGameIdentifiers = outsideGames.Where(g => !IsFound(g));

		return new GetGamesResult
		{
			FoundGames = igdbResults,
			FoundGameIdentifiers = foundGameIdentifiers,
			NotFoundGamesIdentifiers = notFoundGameIdentifiers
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
				.AddFilter(Filter<ExternalGame>.In(eg => eg.Game, gameIdChunk))
				.SetSort(new SortExpression("created_at", SortDirection.Descending))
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

	private static Dictionary<string, string> CleanseGameNames(List<string> gameNames)
	{
		Dictionary<string, string> results = new(StringComparer.OrdinalIgnoreCase);

		foreach (var gameName in gameNames)
		{
			if (!results.ContainsKey(gameName))
				results.Add(gameName, CleanseGameName(gameName));
		}

		return results;
	}

	private static string CleanseGameName(string gameName)
	{
		return gameName
			.Replace("™", "", StringComparison.Ordinal)
			.Replace("®", "", StringComparison.Ordinal)
			.Replace("©", "", StringComparison.Ordinal)
			.Trim();
	}
}