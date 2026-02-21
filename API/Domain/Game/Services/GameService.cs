using API.Data;
using API.Domain.Game.Subdomain.LanguageSupport.Models;
using DbCommon.Repositories;
using IgdbExternalGame = IGDB.Models.IgdbEntities.ExternalGame;


namespace API.Domain.Game.Services;

public class GameService(GenericRepository<Models.Game, GameLibraryDbContext> gameRepository) : IGameService
{
	public async Task<IEnumerable<Models.Game>> ListAsync()
	{
		return await gameRepository.ListAsync();
	}

	public async Task<IEnumerable<Models.Game>> CreateManyFromIgdbGamesAsync(IEnumerable<IgdbExternalGame> igdbGames)
	{
		var gamesToSave = new List<Models.Game>();

		foreach (var igdbGame in igdbGames)
		{
			try
			{
				
				if(igdbGame.Game == null)
					continue;
				
				var gameToSave = new Models.Game()
				{
					Name = igdbGame.Game.Name ?? string.Empty,
					FirstReleaseDate = igdbGame.Game.FirstReleaseDate,
					Storyline = igdbGame.Game.Storyline,
					Summary = igdbGame.Game.Summary,
					GameTypeId = igdbGame.Game.GameType?.Id,
					CoverId = igdbGame.Game.Cover?.ImageId,
				};

				if (igdbGame.Game.Genres is not null)
				{
					gameToSave.GenreIds = igdbGame.Game.Genres?.Select(g => g.Id).ToArray() ?? [];
				}


				if (igdbGame.Game.LanguageSupports is not null)
				{
					gameToSave.LanguageSupports = igdbGame.Game.LanguageSupports?
						.Select(ls => new LanguageSupport
						{
							LanguageId = ls.Language!.Id, 
							LanguageSupportTypeId = ls.LanguageSupportType!.Id
						})
						.ToList() ?? [];
				}
				
			
				gamesToSave.Add(gameToSave);
			}
			catch (Exception e)
			{
				Console.WriteLine(e);
				throw;
			}
		
		}
		
		await gameRepository.InsertManyAsync(gamesToSave);
		await gameRepository.SaveChangesAsync();
	
		return gamesToSave;
	}

	public async Task<IEnumerable<Models.Game>> CreateManyFromUnknownSource(IEnumerable<Models.Game> games)
	{
		var gamesArray = games as Models.Game[] ?? games.ToArray();
		
		await gameRepository.InsertManyAsync(gamesArray);
		await gameRepository.SaveChangesAsync();
		
		return gamesArray;
	}
}