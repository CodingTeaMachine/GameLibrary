using System.Reflection;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.Sync;
using IGDB.Client.Services.Games;
using IGDB.Moc.Data;

namespace IGDB.Moc.Services.Games;

public class IgdbGameService : IIgdbGameService
{
	public Task<GetGamesResult> GetGamesAsync(List<GameFromStorefrontIdentifier> outsideGames, long gameSrouceId)
	{
		var rng = new Random();

		var foundGameIds = outsideGames
			.Where(_ => rng.NextDouble() > 0.2) // 80% chance of finding each game
			.ToList();

		var notFoundIds = outsideGames.Except(foundGameIds).ToList();

		var foundGames = foundGameIds
			.Select(id => MocExternalGame.GetFakeGame(id.GameId, gameSrouceId))
			.ToList();

		var result = new GetGamesResult
		{
			FoundGames = foundGames,
			FoundGameIdentifiers = foundGameIds,
			NotFoundGamesIdentifiers = notFoundIds
		};

		return Task.FromResult(result);
	}

	public Task<Stream> GetCoverImageAsync(string imageId)
	{
		var assemblyDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)!;
		var imagePath = Path.Combine(assemblyDir, "Data", "TheWitcher3WildHunt.png");

		Stream stream = File.OpenRead(imagePath);
		return Task.FromResult(stream);
	}

	public Task<List<GameWithExternalSources>> GetGameSourcesAsync(List<long> gameIdList)
	{
		List<GameWithExternalSources> result =
		[
			new()
			{
				GameId = 1,
				ExternalSourceList = new List<GameExternalGameSource>
				{
					new()
					{
						Uid = "s-1",
						GameSourceId = ExternalGameSourceConst.Steam.Id
					},
					new()
					{
						Uid = "s-2",
						GameSourceId = ExternalGameSourceConst.EpicGamesStore.Id
					},
					new()
					{
						Uid = "s-3",
						GameSourceId = ExternalGameSourceConst.Gog.Id
					},
					new()
					{
						Uid = "s-4",
						GameSourceId = ExternalGameSourceConst.XboxMarketplace.Id
					},
					new()
					{
						Uid = "s-5",
						GameSourceId = ExternalGameSourceConst.PlaystationStoreUs.Id
					},
				}
			}
		];

		return Task.FromResult(result);
	}
}