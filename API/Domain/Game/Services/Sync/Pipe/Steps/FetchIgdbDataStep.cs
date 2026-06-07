using API.Domain.Storefront.Providers.S_Igdb.Handlers;

namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public partial class FetchIgdbDataStep(
	ISyncIgdbHandler syncIgdbHandler,
	ILogger<FetchIgdbDataStep> logger
) : ISyncPipelineStep
{
	public int Order => 4;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		var igdbResult = await syncIgdbHandler.GetGamesAsync(context.UnsyncedGameIds, context.StorefrontId);
		var gamesWithCoverIdSet = await syncIgdbHandler.SaveGameImagesAsync(igdbResult.FoundGames.ToList());
		context.GamesToSave.AddRange(gamesWithCoverIdSet);
		context.IgdbNotFoundGameIds = igdbResult.NotFoundGameIds.ToList();

		LogIgdbRequestResult(context.UnsyncedGameIds.Count, igdbResult.FoundGameIds.Count(),
			igdbResult.NotFoundGameIds.Count());

		return context;
	}

	[LoggerMessage(LogLevel.Information,
		"Total requested from IGDB.Client: {Total}, Found on IGDB.Client: {Found}, Not found on IGDB.Client: {NotFound}")]
	partial void LogIgdbRequestResult(int total, int found, int notFound);
}