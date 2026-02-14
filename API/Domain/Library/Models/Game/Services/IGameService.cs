namespace API.Domain.Library.Models.Game.Services;

public interface IGameService
{
	public Task<IEnumerable<Models.Game>> ListAsync();
}