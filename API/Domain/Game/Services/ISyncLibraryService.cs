namespace API.Domain.Game.Services;

public interface ISyncLibraryService
{
	public long StorefrontId { get; }
	
	public Task SyncAsync(string authToken);
}