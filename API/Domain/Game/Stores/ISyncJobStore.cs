using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Stores;

public interface ISyncJobStore
{
	Guid CreateJob();
	IAsyncEnumerable<SyncUpdate> WatchAsync(Guid jobId, CancellationToken ct);
	Task PushAsync(Guid jobId, SyncUpdate update);
	public void Complete(Guid jobId);
}