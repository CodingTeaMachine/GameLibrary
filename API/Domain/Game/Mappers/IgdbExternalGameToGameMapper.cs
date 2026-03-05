using API.Domain.Game.Models.Sync;
using API.Domain.Game.Subdomain.GameSource.Models;
using IGDB.Models.IgdbEntities;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Mappers;

public static class IgdbExternalGameToGameMapper
{
	
	public static IEnumerable<OutsideGameMapResult> MapMany(IEnumerable<ExternalGame> igdbGames) => igdbGames.Select(Map);
	
	public static OutsideGameMapResult Map(ExternalGame igdbGame)
	{
		var game =  new Models.Game()
		{
			Name = igdbGame.Game!.Name ?? string.Empty,
			FirstReleaseDate = igdbGame.Game.FirstReleaseDate,
			Storyline = igdbGame.Game.Storyline,
			Summary = igdbGame.Game.Summary,
			GameTypeId = igdbGame.Game.GameType?.Id,
			CoverId = igdbGame.Game.Cover?.ImageId,
			IgdbId = igdbGame.Id,
			GameSource = new GameSource
			{
				SourceType = GameSourceType.IgdbSync,
			}
		};
		
		if (igdbGame.Game.Genres is not null)
		{
			game.GenreIds = igdbGame.Game.Genres.Select(g => g.Id).ToArray();
		}
		
		
		if (igdbGame.Game.LanguageSupports is not null)
		{
			game.LanguageSupports = igdbGame.Game.LanguageSupports
				.Select(ls => new LanguageSupport()
				{
					LanguageId = ls.Language!.Id, 
					LanguageSupportTypeId = ls.LanguageSupportType!.Id
				})
				.ToList();
		}

		return new OutsideGameMapResult(game, igdbGame.Uid!);
	}
	
}