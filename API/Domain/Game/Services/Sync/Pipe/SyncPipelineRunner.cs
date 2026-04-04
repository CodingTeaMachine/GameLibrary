namespace API.Domain.Game.Services.Sync.Pipe;

public class SyncPipelineRunner(IEnumerable<ISyncPipelineStep> steps) : ISyncPipelineRunner
{
	public async Task<SyncContext> RunAsync(SyncContext context)
	{
		foreach (var step in steps.OrderBy(s => s.Order))
		{
			context = await step.ExecuteAsync(context);
		}
		
		return context;
	}
}