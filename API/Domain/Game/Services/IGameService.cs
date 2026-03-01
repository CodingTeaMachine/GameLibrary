namespace API.Domain.Game.Services;
using IgdbExternalGame = IGDB.Models.IgdbEntities.ExternalGame;


public interface IGameService
{
	public Task<IEnumerable<Models.Game>> ListAsync();
	
	public Task<IEnumerable<Models.Game>> CreateManyAsync(IEnumerable<Models.Game> games);
}