namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class FetchStorefrontGamesStep(ILogger<FetchStorefrontGamesStep> logger) : ISyncPipelineStep
{
	public int Order => 2;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		context.GamesFromStorefront = await context.StorefrontHandler.GetGamesAsync(context.UserId);

		logger.LogInformation("Fetched {Count} games from StorefrontHandler",
			context.GamesFromStorefront.GameIds.Count);

		return context;
	}
}