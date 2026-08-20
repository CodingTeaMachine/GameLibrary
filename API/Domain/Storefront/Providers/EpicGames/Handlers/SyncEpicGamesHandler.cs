using System.Collections.Concurrent;
using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services.Sync;
using API.Domain.GameSource.Models;
using API.Domain.Storefront.Providers.EpicGames.Models;
using API.Domain.Storefront.Providers.EpicGames.Services;
using IGDB.Client.Models.Sync;

namespace API.Domain.Storefront.Providers.EpicGames.Handlers;

public class SyncEpicGamesHandler(
	IEpicGamesLibraryService epicGamesLibraryService,
	IEpicGamesAuthService epicGamesAuthService,
	ISyncCoverImageService syncCoverImageService,
	HttpClient httpClient,
	ILogger<SyncEpicGamesHandler> logger
) : ISyncStorefrontHandler
{
	public long StorefrontId => Storefronts.EpicGamesStore;

	private List<EpicLibraryResponseItem> _gamesFromEpicGames = [];
	private readonly Dictionary<string, string> _gameIdToImageDict = [];

	public async Task<StorefrontGameListOutput> GetGamesAsync(string userId)
	{
		var accessTokenInfo = await epicGamesAuthService.GetAccessTokenInfoAsync(userId);

		epicGamesLibraryService.InitializeAsync(accessTokenInfo.Token);

		_gamesFromEpicGames = await epicGamesLibraryService.GetOwnedGamesAsync();

		return new StorefrontGameListOutput
		{
			GameCount = _gamesFromEpicGames.Count,
			StorefrontId = StorefrontId,
			GamesFromStorefront = _gamesFromEpicGames
				.Where(g => g.CatalogItemId is not null)
				.Select(g => new GameFromStorefrontIdentifier
				{
					GameId = g.CatalogItemId!,
					GameName = g.SandboxName,
				})
				.ToList(),
		};
	}

	public async Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(
		IEnumerable<GameFromStorefrontIdentifier> originalGameIdentifiers)
	{
		var gamesToEnrich = _gamesFromEpicGames
			.Where(g => originalGameIdentifiers.Select(oi => oi.GameId).Contains(g.CatalogItemId));

		var byNamespace = gamesToEnrich
			.GroupBy(g => g.Namespace)
			.ToList();

		var workItems = byNamespace
			.SelectMany(namespaceGroup =>
			{
				var catalogItemIds = namespaceGroup
					.Select(g => g.CatalogItemId!)
					.Distinct()
					.ToList();

				return catalogItemIds
					.Chunk(100)
					.Select(batch => (Namespace: namespaceGroup.Key!, Batch: batch.ToList()));
			})
			.ToList();

		var results = new ConcurrentBag<OutsideGameMapResult>();
		var gameIdToImageDict = new ConcurrentDictionary<string, string>();

		const int maxConcurrency = 5;
		using var semaphore = new SemaphoreSlim(maxConcurrency);

		var tasks = workItems.Select(async item =>
		{
			await semaphore.WaitAsync();
			try
			{
				var gameInfoDict = await epicGamesLibraryService.GetGameInfoAsync(item.Namespace, item.Batch);

				foreach (var (catalogItemId, gameInfo) in gameInfoDict)
				{
					string? coverImage =
						gameInfo.KeyImages.FirstOrDefault(i => i.Type == EpicKeyImageType.Thumbnail)?.Url
						?? gameInfo.KeyImages.FirstOrDefault(i => i.Type == EpicKeyImageType.DieselGameBoxTall)?.Url;

					if (coverImage is not null)
						gameIdToImageDict.TryAdd(catalogItemId, coverImage);

					var gameMapResult = new OutsideGameMapResult
					(
						Game: new Game.Models.Game
						{
							Name = gameInfo.Title,
							CoverId = catalogItemId,
							FirstReleaseDate = gameInfo.FirstReleaseDate,
							Summary = gameInfo.Description,
							AgeRatings = [], // TODO: Get from graphql
							GameSource = new GameSource.Models.GameSource
							{
								SourceType = GameSourceType.StorefrontSync,
								StorefrontId = Storefronts.EpicGamesStore,
							},
							GameOnStorefronts =
							[
								new GameOnStorefront.Models.GameOnStorefront
								{
									StorefrontId = Storefronts.EpicGamesStore,
									StorefrontGameId = gameInfo.Id
								}
							]
						},
						OriginalGameId: catalogItemId
					);

					results.Add(gameMapResult);
				}
			}
			finally
			{
				semaphore.Release();
			}
		});

		await Task.WhenAll(tasks);

		foreach (var kvp in gameIdToImageDict)
			_gameIdToImageDict[kvp.Key] = kvp.Value;

		return results.ToList();
	}

	public async Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games)
	{
		var gamesWithCoverImages = games.Where(g => _gameIdToImageDict.ContainsKey(g.Game.CoverId!));

		List<Game.Models.Game> gamesWithSavedCovers =
			await syncCoverImageService.SaveCoverImagesAsync(gamesWithCoverImages.Select(g => g.Game).ToList(),
				g => httpClient.GetStreamAsync(_gameIdToImageDict[g.CoverId!]));

		foreach (var game in games.Where(g =>
			         !string.IsNullOrEmpty(g.Game.CoverId) && !gamesWithSavedCovers.Contains(g.Game)))
		{
			game.Game.CoverId = null;
		}

		return games;
	}
}