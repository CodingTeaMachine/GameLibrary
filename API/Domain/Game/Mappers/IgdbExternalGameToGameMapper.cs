using IGDB.Models.IgdbEntities;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Mappers;

public static class IgdbExternalGameToGameMapper
{
	public static Models.Game Map(ExternalGame igdbGame)
	{
		var game =  new Models.Game()
		{
			Name = igdbGame.Game!.Name ?? string.Empty,
			FirstReleaseDate = igdbGame.Game.FirstReleaseDate,
			Storyline = igdbGame.Game.Storyline,
			Summary = igdbGame.Game.Summary,
			GameTypeId = igdbGame.Game.GameType?.Id,
			CoverId = igdbGame.Game.Cover?.ImageId,
		};
		
		if (igdbGame.Game.Genres is not null)
		{
			game.GenreIds = igdbGame.Game.Genres?.Select(g => g.Id).ToArray() ?? [];
		}
		
		
		if (igdbGame.Game.LanguageSupports is not null)
		{
			game.LanguageSupports = igdbGame.Game.LanguageSupports?
				.Select(ls => new LanguageSupport()
				{
					LanguageId = ls.Language!.Id, 
					LanguageSupportTypeId = ls.LanguageSupportType!.Id
				})
				.ToList() ?? [];
		}

		return game;
	}
	
	public static IEnumerable<Models.Game> MapMany(IEnumerable<ExternalGame> igdbGames) => igdbGames.Select(Map);
}