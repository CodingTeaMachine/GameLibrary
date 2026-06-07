using API.Domain.Game.Mappers;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services.Sync;
using API.Domain.Storefront.Mappers;
using IGDB.Client.Services.Games;

namespace API.Domain.Storefront.Providers.S_Igdb.Handlers;

public class SyncIgdbHandler(
	IIgdbGameService igdbGameService,
	ISyncCoverImageService syncCoverImageService,
	IStorefrontIdToIgdbStorefrontMapper storefrontIdToIgdbStorefrontMapper,
	IgdbExternalGameToGameMapper igdbExternalGameToGameMapper
) : ISyncIgdbHandler
{
	public async Task<IgdbGetGamesOutput> GetGamesAsync(List<string> outsideGameIds, long storefrontId)
	{
		var igdbStorefrontId = storefrontIdToIgdbStorefrontMapper.Map(storefrontId);
		var igdbResults = await igdbGameService.GetGamesAsync(outsideGameIds, igdbStorefrontId);
		var igdbExternalGames =
			await igdbGameService.GetGameSourcesAsync(igdbResults.FoundGames.Select(g => g.Game!.Id).ToList());

		return new IgdbGetGamesOutput
		{
			FoundGames = (await igdbExternalGameToGameMapper.MapListAsync(igdbResults.FoundGames, igdbExternalGames))
				.ToList(),
			FoundGameIds = igdbResults.FoundGameIds.ToList(),
			NotFoundGameIds = igdbResults.NotFoundGameIds.ToList(),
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