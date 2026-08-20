using API.Domain.GameOnStorefront.Services;

namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class FilterAlreadySyncedStep(
	IGameOnStorefrontService gameOnStorefrontService,
	ILogger<FilterAlreadySyncedStep> logger
) : ISyncPipelineStep
{
	public int Order => 3;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		context.UnsyncedGames = await gameOnStorefrontService
			.FilterAlreadySyncedOutsiderGameIdsAsync(context.GamesFromStorefront.GamesFromStorefront);

		logger.LogInformation("After filtering syncing {FilteredCount} games from the original {OriginalCount}.",
			context.UnsyncedGames.Count, context.GamesFromStorefront.GameCount);

		return context;
	}
}