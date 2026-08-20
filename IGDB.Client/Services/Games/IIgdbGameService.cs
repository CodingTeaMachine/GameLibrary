using IGDB.Client.Models.Sync;

namespace IGDB.Client.Services.Games;

public interface IIgdbGameService
{
	public Task<GetGamesResult> GetGamesAsync(List<GameFromStorefrontIdentifier> outsideGames, long gameSrouceId);
	public Task<Stream> GetCoverImageAsync(string imageId);
	public Task<List<GameWithExternalSources>> GetGameSourcesAsync(List<long> gameIdList);
}