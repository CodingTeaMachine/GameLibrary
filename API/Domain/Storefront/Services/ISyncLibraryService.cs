namespace API.Domain.Storefront.Services;

public interface ISyncLibraryService
{
	public Task SyncAsync(string authToken);
}