namespace API.Domain.Game.Services.Sync.Pipe;

//TODO: Runner should yield after each executed step
public class SyncPipelineRunner(IEnumerable<ISyncPipelineStep> steps) : ISyncPipelineRunner
{
	public async Task<SyncContext> RunAsync(SyncContext context, IProgress<int>? progress, CancellationToken ct)
	{
		var ordered = steps.OrderBy(s => s.Order).ToList();

		for (int i = 0; i < ordered.Count; i++)
		{
			ct.ThrowIfCancellationRequested();
			context = await ordered[i].ExecuteAsync(context);

			var percent = (int)((i + 1) / (float)ordered.Count * 100);
			progress?.Report(percent);
		}

		return context;
	}
}