namespace API.Domain.Game.Services;

public interface IGameService
{
	public Task<IEnumerable<Models.Game>> ListAsync();
}