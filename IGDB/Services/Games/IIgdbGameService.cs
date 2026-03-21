using IGDB.Models.IgdbEntities;
using IGDB.Models.Sync;

namespace IGDB.Services.Games;

public interface IIgdbGameService
{
	public Task<GetGamesResult> GetGamesAsync(List<string> outsideGameIds, long storefrontId); 
	public Task<Stream> GetCoverImageAsync(string imageId);
}