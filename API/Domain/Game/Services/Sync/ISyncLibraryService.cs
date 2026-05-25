namespace API.Domain.Game.Services.Sync;

public interface ISyncLibraryService
{
	public Task SyncAsync(string userId, long storefrontId, Progress<int>? progress = null,
		CancellationToken ct = default);
}