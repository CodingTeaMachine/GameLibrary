using API.Domain.Game.Services.Sync.Pipe;

namespace API.Domain.Game.Services.Sync;

public class SyncLibraryService(
	ISyncPipelineRunner syncPipelineRunner,
	ILogger<SyncLibraryService> logger
	) : ISyncLibraryService
{

	public async Task SyncAsync(long storefrontId)
	{
		var context = new SyncContext
		{
			StorefrontId = storefrontId
		};
		
		try
		{
			await syncPipelineRunner.RunAsync(context);
		}
		catch (Exception e)
		{
			logger.LogError(e, "Sync failed");
			throw;
		}
	}
}