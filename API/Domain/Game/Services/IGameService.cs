namespace API.Domain.Game.Services;

public interface IGameService
{
	public Task<IEnumerable<Models.Game>> ListAsync();

	public Task<IEnumerable<Models.Game>> CreateManyAsync(IEnumerable<Models.Game> games);

	public Task<Models.Game> GetByIdAsync(long id);
	public Task<Models.Game> GetByIdForViewAsync(long id);
}