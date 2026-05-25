using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using API.Domain.Game.Models.Sync;

namespace API.Domain.Game.Stores;

public class SyncJobStore : ISyncJobStore
{
	private readonly ConcurrentDictionary<Guid, Channel<SyncUpdate>> _jobs = new();

	public Guid CreateJob()
	{
		var jobId = Guid.NewGuid();
		_jobs[jobId] = Channel.CreateUnbounded<SyncUpdate>();
		return jobId;
	}

	public async IAsyncEnumerable<SyncUpdate> WatchAsync(Guid jobId, [EnumeratorCancellation] CancellationToken ct)
	{
		if (!_jobs.TryGetValue(jobId, out var channel)) yield break;

		await foreach (var update in channel.Reader.ReadAllAsync(ct))
			yield return update;
	}

	public async Task PushAsync(Guid jobId, SyncUpdate update)
	{
		if (_jobs.TryGetValue(jobId, out var channel))
			await channel.Writer.WriteAsync(update);

		if (update.Status is SyncStatus.Done or SyncStatus.Failed)
			Complete(jobId);
	}

	public void Complete(Guid jobId)
	{
		if (_jobs.TryGetValue(jobId, out var channel))
			channel.Writer.Complete();
	}
}