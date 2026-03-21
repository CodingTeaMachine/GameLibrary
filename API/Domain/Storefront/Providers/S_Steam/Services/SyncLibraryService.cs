using System.Collections.Concurrent;
using API.Data;
using API.Data.Converters.Configuration;
using API.Domain.Game.Mappers;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Services;
using API.Domain.Game.Subdomain.GameOnStorefront.Services;
using API.Domain.Storefront.Providers.S_Steam.Mappers;
using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;
using API.Domain.Storefront.Providers.S_Steam.Services.SteamAPI;
using API.Domain.User.OwnedGames.Services;
using API.Domain.User.Session.Services;
using IGDB.Models.ConstantTables;
using IGDB.Services.Games;
using Microsoft.Extensions.Options;

namespace API.Domain.Storefront.Providers.S_Steam.Services;

public class SyncLibraryService(
    ISteamApiService steamApiService,
    IIgdbGameService igdbGameService,
    IGameService gameService,
    IGameOnStorefrontService gameOnStorefrontService,
    IUserOwnedGameOnStorefrontService userOwnedGameOnStorefrontService,
    ISessionService sessionService,
    GameLibraryDbContext dbContext,
    IOptions<ImageStorageConfiguration> imageStorageConfiguration,
    ILogger<SyncLibraryService> logger
) : ISyncLibraryService
{
    private static readonly ParallelOptions ParallelOptions = new() { MaxDegreeOfParallelism = 5 };
    private string CoverImagesPath => imageStorageConfiguration.Value.CoverImages;
    
    public long StorefrontId => Storefronts.Steam;

    public async Task SyncAsync()
    {
        #region GET GAMES FROM STEAM

        var storefrontConnection = await sessionService.GetStorefrontConnectionAsync(StorefrontId);

        if (storefrontConnection == null)
        {
            logger.LogWarning("User is not logged into Steam");
            throw new UnauthorizedAccessException("User is not logged into Steam"); // TODO: i18n
        }

        
        logger.LogDebug("Requesting games from steam");
        GetOwnedGamesOutput steamGames = await steamApiService.GetOwnedGamesAsync(new GetOwnedGamesInput
            { SteamId = storefrontConnection.Token, IncludePlayedFreeGames = false, IncludeAppInfo = true });

        if (steamGames.GameCount == 0)
        {
            logger.LogWarning("No games found on Steam");
            return;
        }

        var steamGameIds = steamGames.Games.Select(g => g.AppId.ToString()).ToList();
        var steamGameIdsNotYetSynced =
            (await gameOnStorefrontService.FilterAlreadySyncedOutsiderGameIdsAsync(steamGameIds, Storefronts.Steam))
            .ToList();

        logger.LogDebug("We already had {Count} games saved from Steam. Requesting {NewGameCount} new games.",
            steamGameIds.Count - steamGameIdsNotYetSynced.Count, steamGameIdsNotYetSynced.Count);

        #endregion

        #region GET GAMES FROM IGDB

        logger.LogDebug("Requesting games from igdb");
        var igdbResults = await igdbGameService.GetGamesAsync(steamGameIdsNotYetSynced, ExternalGameSourceConst.Steam.Id);

        List<OutsideGameMapResult> outsideGameMapResult = IgdbExternalGameToGameMapper.MapMany(igdbResults.FoundGames).ToList();

        List<string> gameCoverIds = outsideGameMapResult
            .Where(g => !string.IsNullOrEmpty(g.Game.CoverId))
            .Select(g => g.Game.CoverId!)
            .ToList();

        List<string> igdbGameCoverIds = await SaveIgdbCoverImagesAsync(gameCoverIds);

        outsideGameMapResult
            .Where(g => !string.IsNullOrEmpty(g.Game.CoverId) && !igdbGameCoverIds.Contains(g.Game.CoverId))
            .ToList()
            .ForEach(g => g.Game.CoverId = null);

        #endregion

        #region MAP STEAM GAMES NOT FOUND IN IGDB

        if (igdbResults.NotFoundGameIds.Any())
        {
            List<SteamGameDto> steamGamesNotFoundInIgdb =
                steamGames.Games.Where(g => igdbResults.NotFoundGameIds.Contains(g.AppId.ToString())).ToList();

            logger.LogDebug("We found {Count} games on Steam that are not in IGDB. Saving them.",
                steamGamesNotFoundInIgdb.Count);

            var steamGamesToSave = SteamGameToGameMapper.MapMany(steamGamesNotFoundInIgdb).ToList();
            List<string> gamesWithCoverImages = await SaveSteamCoverImagesAsync(steamGamesToSave.Select(s => s.OriginalGameId).ToList());

            gamesWithCoverImages.ForEach(gameId => steamGamesToSave.First(s => s.OriginalGameId == gameId).Game.CoverId = gameId);

            outsideGameMapResult.AddRange(steamGamesToSave);
        }

        #endregion

        #region SAVE SYNC RESULTS

        await using var transaction = await dbContext.Database.BeginTransactionAsync();

        try
        {
            var gamesToSave = outsideGameMapResult.Select(g => g.Game).ToList();
            List<Game.Models.Game> savedGames = (await gameService.CreateManyAsync(gamesToSave)).ToList();

            logger.LogDebug("Saved {Count} games", savedGames.Count);

            Dictionary<string, long> steamGameIdToGameIdMap =
                outsideGameMapResult.ToDictionary(x => x.OriginalGameId, x => x.Game.Id);

            logger.LogDebug("Saving games to Steam storefront");
            await gameOnStorefrontService.SaveGamesToStorefrontAsync(steamGameIdToGameIdMap, Storefronts.Steam);

            logger.LogDebug("Saving games to user");
            await userOwnedGameOnStorefrontService.SaveToCurrentUserAsync(savedGames, Storefronts.Steam);

            await transaction.CommitAsync();
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            logger.LogError(e, "Error saving games to database");
            throw;
        }

        #endregion
    }

    private async Task<List<string>> SaveIgdbCoverImagesAsync(List<string> coverIds)
    {
        return await SaveCoverImagesAsync(coverIds, GetIgdbImageStreamAsync);
    }

    private async Task<List<string>> SaveSteamCoverImagesAsync(List<string> gameIds)
    {
        return await SaveCoverImagesAsync(gameIds, GetSteamImageStreamAsync);
    }

    private async Task<List<string>> SaveCoverImagesAsync(List<string> ids, Func<string, Task<Stream>> getStream)
    {
        Directory.CreateDirectory(CoverImagesPath);

        var saved = new ConcurrentBag<string>();

        await Parallel.ForEachAsync(ids, ParallelOptions, async (id, cancelToken) =>
        {
            var filePath = Path.Combine(CoverImagesPath, id + ".jpg");

            if (File.Exists(filePath))
            {
                saved.Add(id);
                return;
            }

            try
            {
                await using Stream imageStream = await getStream(id);
                await using var fileStream = File.Create(filePath);
                await imageStream.CopyToAsync(fileStream, cancelToken);
                saved.Add(id);
            }
            catch (Exception e)
            {
                logger.LogError(e, "Error saving cover image for id: {Id}", id);
            }
        });

        return saved.ToList();
    }

    private async Task<Stream> GetIgdbImageStreamAsync(string imageId) =>
        await igdbGameService.GetCoverImageAsync(imageId);

    private async Task<Stream> GetSteamImageStreamAsync(string gameId)
    {
        try
        {
            return await steamApiService.GetCoverImageAsync(gameId);
        }
        catch (HttpRequestException)
        {
            return await steamApiService.GetHeaderImageAsync(gameId);
        }
    }
}