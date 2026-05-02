namespace API.Domain.Game.Services;

public interface IGameViewService
{
	public Task<Models.Game> GetByIdAsync(long id);
}