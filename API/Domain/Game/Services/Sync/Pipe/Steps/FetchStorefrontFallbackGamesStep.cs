namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class FetchStorefrontFallbackGamesStep(ILogger<FetchStorefrontFallbackGamesStep> logger) : ISyncPipelineStep
{
	public int Order => 5;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		if (context.IgdbNotFoundGameIdentifiers.Count == 0)
		{
			logger.LogInformation("All games were found on IGDB.Client. Skipping fallback.");
			return context;
		}

		var enriched = await context.StorefrontHandler.EnrichGamesAsync(context.IgdbNotFoundGameIdentifiers);
		var saved = await context.StorefrontHandler.SaveGameImagesAsync(enriched.ToList());
		context.GamesToSave.AddRange(saved);

		logger.LogInformation("Fetched {Count} fallback games from StorefrontHandler", saved.Count);

		return context;
	}
}