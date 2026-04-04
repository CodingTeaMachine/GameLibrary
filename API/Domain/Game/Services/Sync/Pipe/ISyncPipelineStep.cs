namespace API.Domain.Game.Services.Sync.Pipe;

public interface ISyncPipelineStep
{
	public int Order { get; }
	Task<SyncContext> ExecuteAsync(SyncContext context);
}