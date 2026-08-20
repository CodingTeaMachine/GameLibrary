using API.Domain.Storefront.Providers.Igdb.Handlers;

namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public partial class FetchIgdbDataStep(
	ISyncIgdbHandler syncIgdbHandler,
	ILogger<FetchIgdbDataStep> logger
) : ISyncPipelineStep
{
	public int Order => 4;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		var igdbResult = await syncIgdbHandler.GetGamesAsync(context.UnsyncedGames, context.StorefrontId);
		var gamesWithCoverIdSet = await syncIgdbHandler.SaveGameImagesAsync(igdbResult.FoundGames.ToList());
		context.GamesToSave.AddRange(gamesWithCoverIdSet);
		context.IgdbNotFoundGameIdentifiers = igdbResult.NotFoundGameIdentifiers.ToList();

		LogIgdbRequestResult(context.UnsyncedGames.Count, igdbResult.FoundGameIdentifiers.Count(),
			igdbResult.NotFoundGameIdentifiers.Count());

		return context;
	}

	[LoggerMessage(LogLevel.Information,
		"Total requested from IGDB.Client: {Total}, Found on IGDB.Client: {Found}, Not found on IGDB.Client: {NotFound}")]
	partial void LogIgdbRequestResult(int total, int found, int notFound);
}