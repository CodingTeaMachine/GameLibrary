using API.Data;

namespace API.Domain.User.SyncLibraryEvent.Services;

public class SyncLibraryEventService(GameLibraryDbContext dbContext) : ISyncLibraryEventService
{
	public async Task CreateAsync(Models.SyncLibraryEvent syncLibraryEvent)
	{
		await dbContext.SyncLibraryEvents.AddAsync(syncLibraryEvent);
		await dbContext.SaveChangesAsync();
	}
}