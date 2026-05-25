using API.Domain.Game.Services.Sync.Pipe;

namespace API.Domain.Game.Services.Sync;

public class SyncLibraryService(
	ISyncPipelineRunner syncPipelineRunner,
	ILogger<SyncLibraryService> logger
) : ISyncLibraryService
{
	public async Task SyncAsync(string userId, long storefrontId, Progress<int>? progress = null,
		CancellationToken ct = default)
	{
		var context = new SyncContext
		{
			StorefrontId = storefrontId,
			UserId = userId
		};

		try
		{
			await syncPipelineRunner.RunAsync(context, progress, ct);
		}
		catch (Exception e)
		{
			logger.LogError(e, "Sync failed");
			throw;
		}
	}
}