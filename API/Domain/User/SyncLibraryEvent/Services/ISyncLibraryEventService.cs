namespace API.Domain.User.SyncLibraryEvent.Services;

public interface ISyncLibraryEventService
{
	public Task CreateAsync(Models.SyncLibraryEvent syncLibraryEvent);
}