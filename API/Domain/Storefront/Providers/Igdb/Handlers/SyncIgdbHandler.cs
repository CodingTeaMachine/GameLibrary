using API.Domain.Game.Mappers;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services.Sync;
using API.Domain.Storefront.Mappers;
using IGDB.Client.Models.Sync;
using IGDB.Client.Services.Games;

namespace API.Domain.Storefront.Providers.Igdb.Handlers;

public class SyncIgdbHandler(
	IIgdbGameService igdbGameService,
	ISyncCoverImageService syncCoverImageService,
	IStorefrontIdToIgdbStorefrontMapper storefrontIdToIgdbStorefrontMapper,
	IgdbExternalGameToGameMapper igdbExternalGameToGameMapper
) : ISyncIgdbHandler
{
	public async Task<IgdbGetGamesOutput> GetGamesAsync(List<GameFromStorefrontIdentifier> outsideGames,
		long storefrontId)
	{
		var igdbStorefrontId = storefrontIdToIgdbStorefrontMapper.Map(storefrontId);
		var igdbResults = await igdbGameService.GetGamesAsync(outsideGames, igdbStorefrontId);
		var igdbExternalGamesSources =
			await igdbGameService.GetGameSourcesAsync(igdbResults.FoundGames.Select(g => g.Game!.Id).ToList());

		var igdbStorefrontIdForInputStorefrontId = storefrontIdToIgdbStorefrontMapper.Map(storefrontId);

		foreach (var igdbExternalGamesSource in igdbExternalGamesSources.Where(igdbExternalGamesSource =>
			         igdbExternalGamesSource.ExternalSourceList.All(s =>
				         s.GameSourceId != igdbStorefrontIdForInputStorefrontId)))
		{
			igdbExternalGamesSource.ExternalSourceList.Add(new GameExternalGameSource
			{
				GameSourceId = igdbStorefrontIdForInputStorefrontId,
				Uid = string.Empty
			});
		}

		var igdbMapResult =
			(await igdbExternalGameToGameMapper.MapListAsync(igdbResults.FoundGames, igdbExternalGamesSources))
			.ToList();

		return new IgdbGetGamesOutput
		{
			FoundGames = igdbMapResult,
			FoundGameIdentifiers = igdbResults.FoundGameIdentifiers.ToList(),
			NotFoundGameIdentifiers = igdbResults.NotFoundGamesIdentifiers.ToList(),
		};
	}

	public async Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games)
	{
		List<Game.Models.Game> gamesWithSavedCovers =
			await syncCoverImageService.SaveCoverImagesAsync(games.Select(g => g.Game).ToList(),
				GetIgdbImageStreamAsync);

		foreach (var game in games.Where(g =>
			         !string.IsNullOrEmpty(g.Game.CoverId) && !gamesWithSavedCovers.Contains(g.Game)))
		{
			game.Game.CoverId = null;
		}

		return games;
	}

	private async Task<Stream> GetIgdbImageStreamAsync(Game.Models.Game game) =>
		await igdbGameService.GetCoverImageAsync(game.CoverId!);
}