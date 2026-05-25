namespace API.Domain.Game.Services.Sync.Pipe;

public interface ISyncPipelineRunner
{
	Task<SyncContext> RunAsync(SyncContext context, IProgress<int>? progress, CancellationToken ct);
}