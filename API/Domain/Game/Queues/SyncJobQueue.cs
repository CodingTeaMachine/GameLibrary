using System.Threading.Channels;
using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Queues;

public class SyncJobQueue : ISyncJobQueue
{
	private readonly Channel<SyncJob> _channel = Channel.CreateUnbounded<SyncJob>();

	public Guid Enqueue(SyncJob job)
	{
		_channel.Writer.TryWrite(job);
		return job.JobId;
	}

	public IAsyncEnumerable<SyncJob> ReadAllAsync(CancellationToken ct)
		=> _channel.Reader.ReadAllAsync(ct);
}