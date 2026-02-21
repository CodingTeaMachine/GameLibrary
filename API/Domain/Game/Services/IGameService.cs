namespace API.Domain.Game.Services;
using IgdbExternalGame = IGDB.Models.IgdbEntities.ExternalGame;


public interface IGameService
{
	public Task<IEnumerable<Models.Game>> ListAsync();
	
	public Task<IEnumerable<Models.Game>> CreateManyFromIgdbGamesAsync(IEnumerable<IgdbExternalGame> igdbGames);
	public Task<IEnumerable<Models.Game>> CreateManyFromUnknownSource(IEnumerable<Models.Game> games);
}