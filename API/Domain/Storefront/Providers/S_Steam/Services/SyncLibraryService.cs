using API.Domain.Game.Services;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;
using API.Domain.Storefront.Services;
using API.Domain.User.ApplicationUser.Models;
using API.Domain.User.OwnedGames.Models;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using IGDB.Client;
using IGDB.Client.Filters;
using IGDB.Models.ConstantTables;
using IgdbExternalGame = IGDB.Models.IgdbEntities.ExternalGame;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

public class SyncLibraryService(
	ISessionService sessionService,
	ISteamApiService steamApiService,
	IGameService gameService,
	IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
	IIgdbClient igdbClient
) : ISyncLibraryService
{
	private readonly string[] _gameSyncFields =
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

	public async Task SyncAsync()
	{
		var storefrontConnection = await sessionService.GetStorefrontConnectionAsync(Storefronts.Steam);

		/*
		 TODO: i18n
		 TODO: Move to middleware
		 TODO: Skip already synced games
		 TODO: Save steam IDs when syncing
		 */
		if (storefrontConnection == null)
			throw new UnauthorizedAccessException("User is not logged into the storefront!");

		GetOwnedGamesOutput steamGames = await steamApiService.GetOwnedGamesAsync(new GetOwnedGamesInput
			{ SteamId = storefrontConnection.Token, IncludePlayedFreeGames = false, IncludeAppInfo = true });

		if (steamGames.GameCount == 0)
			return;

		var steamGameIdChunks = steamGames
			.Games
			.Select(g => g.AppId)
			.Chunk(IgdbDefaults.IgdbMaxEntityLimit);

		var queryBuilders = new List<IIgdbQueryBuilder>();

		foreach (var steamGameIdChunk in steamGameIdChunks)
		{
			var igdbQueryBuilder = new IgdbQueryBuilder<IgdbExternalGame>();
			igdbQueryBuilder = igdbQueryBuilder
				.SetFields(_gameSyncFields)
				.AddFilter(new ListFilter<IgdbExternalGame, int>(eg => eg.Uid, QueryType.InOr, steamGameIdChunk))
				.AddFilter(new ScalarFilter<IgdbExternalGame, ulong>(eg => eg.ExternalGameSource, QueryType.Equal,
					ExternalGameSourceConst.Steam.Id))
				.SetLimit(steamGameIdChunk.Length);

			queryBuilders.AddRange(igdbQueryBuilder);
		}

		var igdbResults = await igdbClient.ChunkedQueryAsync<IgdbExternalGame>(queryBuilders);
		
		var savedGames = new List<Game.Models.Game>();
		
		var igdbSavedGames= await gameService.CreateManyFromIgdbGamesAsync(igdbResults);
		
		savedGames.AddRange(igdbSavedGames);
		

		if (igdbResults.Count != steamGames.GameCount)
		{
			var foundGames = igdbResults.Select(g => ulong.Parse(g.Uid!));
			IEnumerable<SteamGameDto> gamesNotFoundInIgdb = steamGames.Games.Where(g => !foundGames.Contains((ulong)g.AppId));

			IEnumerable<Game.Models.Game> gamesToSave = gamesNotFoundInIgdb.Select(g => new Game.Models.Game
			{
				Name = g.Name!
			});

			var steamGamesWithoutIgdbRecord = await gameService.CreateManyFromUnknownSource(gamesToSave);
			savedGames.AddRange(steamGamesWithoutIgdbRecord);
		}

		ApplicationUser currentUser = (await sessionService.GetCurrentUserAsync())!;

		IEnumerable<UserOwnedGameOnStorefront> userOwnedGameOnStorefront = savedGames.Select(sg => new UserOwnedGameOnStorefront
		{
			UserId = currentUser.Id,
			GameId = sg.Id,
			StorefrontId = Storefronts.Steam
		});
		
		await userOwnedGameOnStorefrontService.CreateManyAsync(userOwnedGameOnStorefront);
	}
}