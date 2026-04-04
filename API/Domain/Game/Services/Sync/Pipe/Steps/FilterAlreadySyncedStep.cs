using API.Domain.Game.Subdomain.GameOnStorefront.Services;

namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class FilterAlreadySyncedStep(
	IGameOnStorefrontService gameOnStorefrontService,
	ILogger<FilterAlreadySyncedStep> logger
	) : ISyncPipelineStep
{
	public int Order => 3;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		context.UnsyncedGameIds = await gameOnStorefrontService
			.FilterAlreadySyncedOutsiderGameIdsAsync(context.GamesFromStorefront.GameIds, context.StorefrontId);

		logger.LogInformation("After filtering syncing {FilteredCount} games from the original {OriginalCount}.", context.UnsyncedGameIds.Count, context.GamesFromStorefront.GameIds.Count);
		
		return context;
	}
}