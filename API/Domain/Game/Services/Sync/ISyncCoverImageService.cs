namespace API.Domain.Game.Services.Sync;

public interface ISyncCoverImageService
{
	Task<List<Models.Game>> SaveCoverImagesAsync(List<Models.Game> gameList, Func<Models.Game, Task<Stream>> streamProvider);
}