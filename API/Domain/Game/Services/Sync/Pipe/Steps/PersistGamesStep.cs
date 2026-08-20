namespace API.Domain.Game.Services.Sync.Pipe.Steps;

public class PersistGamesStep(ISyncGamesToUserUnit syncGamesToUserUnit) : ISyncPipelineStep
{
	public int Order => 6;

	public async Task<SyncContext> ExecuteAsync(SyncContext context)
	{
		await syncGamesToUserUnit.SaveGamesToUserAsync(
			context.UserId,
			context.GamesToSave.Select(g => g.Game),
			context.GamesFromStorefront.GamesFromStorefront,
			context.StorefrontId);

		return context;
	}
}