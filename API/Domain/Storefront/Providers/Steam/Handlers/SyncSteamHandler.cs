using API.Domain.Game.Exceptions;
using API.Domain.Game.Handlers.Sync;
using API.Domain.Game.Mappers;
using API.Domain.Game.Models;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services.Sync;
using API.Domain.Storefront.Providers.Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.Steam.Services.SteamAPI;
using API.Domain.StorefrontConnection.Services;

namespace API.Domain.Storefront.Providers.Steam.Handlers;

public class SyncSteamHandler(
	ISteamApiService steamApiService,
	IStorefrontConnectionService storefrontConnectionService,
	IStorefrontGameToGameMapper<SteamGameDto> steamGameToGameMapper,
	ISyncCoverImageService syncCoverImageService,
	ILogger<SyncSteamHandler> logger
) : ISyncStorefrontHandler
{
	public long StorefrontId => Storefronts.Steam;

	private readonly List<SteamGameDto> _gamesFromSteam = [];

	/// <summary>
	/// 
	/// </summary>
	/// <returns></returns>
	/// <exception cref="UnauthorizedAccessException">Thrown when the user is not logged into Steam</exception>
	/// <exception cref="NoGamesOnStorefrontException">Thrown when the user has no games on Steam</exception>
	public async Task<StorefrontGameListOutput> GetGamesAsync(string userId)
	{
		var storefrontConnection = await storefrontConnectionService.GetByUserAndStorefrontId(userId, StorefrontId);

		if (storefrontConnection == null)
		{
			logger.LogWarning("User is not logged into Steam");
			throw new UnauthorizedAccessException("User is not logged into Steam"); // TODO: i18n
		}


		GetOwnedGamesOutput steamGames = await steamApiService.GetOwnedGamesAsync(new GetOwnedGamesInput
			{ SteamId = storefrontConnection.Token, IncludePlayedFreeGames = false, IncludeAppInfo = true });

		if (steamGames.GameCount == 0)
		{
			logger.LogWarning("No games found on Steam");
			throw new NoGamesOnStorefrontException("Steam");
		}

		_gamesFromSteam.AddRange(steamGames.Games);

		return new StorefrontGameListOutput
		{
			GameCount = steamGames.GameCount,
			GameIds = steamGames.Games.Select(g => g.AppId.ToString()).ToList(),
			StorefrontId = StorefrontId
		};
	}

	public Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<OutsideGameMapResult> game)
	{
		throw new NotImplementedException();
	}

	public Task<IEnumerable<OutsideGameMapResult>> EnrichGamesAsync(IEnumerable<string> originalGameIdList)
	{
		IEnumerable<OutsideGameMapResult> gamesResult = [];

		foreach (var gameId in originalGameIdList)
		{
			var game = _gamesFromSteam.Find(g => g.AppId.ToString() == gameId);

			if (game == null)
				continue;

			gamesResult = gamesResult.Append(new OutsideGameMapResult
			(
				Game: steamGameToGameMapper.Map(game),
				OriginalGameId: gameId
			));
		}

		return Task.FromResult(gamesResult);
	}


	public async Task<List<OutsideGameMapResult>> SaveGameImagesAsync(List<OutsideGameMapResult> games)
	{
		List<Game.Models.Game> gamesWithSavedCovers =
			await syncCoverImageService.SaveCoverImagesAsync(games.Select(g => g.Game).ToList(),
				GetSteamImageStreamAsync);

		foreach (var game in games.Where(g =>
			         !string.IsNullOrEmpty(g.Game.CoverId) && !gamesWithSavedCovers.Contains(g.Game)))
		{
			game.Game.CoverId = null;
		}

		return games;
	}

	private async Task<Stream> GetSteamImageStreamAsync(Game.Models.Game game)
	{
		try
		{
			return await steamApiService.GetCoverImageAsync(game.CoverId!);
		}
		catch (HttpRequestException)
		{
			return await steamApiService.GetHeaderImageAsync(game.CoverId!);
		}
	}
}