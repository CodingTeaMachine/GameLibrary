using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Queues;

public interface ISyncJobQueue
{
	Guid Enqueue(SyncJob job);
	IAsyncEnumerable<SyncJob> ReadAllAsync(CancellationToken ct);
}