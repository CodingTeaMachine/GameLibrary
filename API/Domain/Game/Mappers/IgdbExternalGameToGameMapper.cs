using API.Domain.Game.Models.Sync;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using API.Domain.Storefront.Mappers;
using IGDB.Models.IgdbEntities;
using IGDB.Models.Sync;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Mappers;

public class IgdbExternalGameToGameMapper(IStorefrontIdToIgdbStorefrontMapper storefrontMapper)
{
	
	public IEnumerable<OutsideGameMapResult> MapList(IEnumerable<ExternalGame> igdbGames, List<GameWithExternalSources> externalSourceList) => 
		igdbGames.Select(g => Map(g, externalSourceList.First(es => es.GameId == g.Game!.Id)));
	
	public OutsideGameMapResult Map(ExternalGame igdbGame, GameWithExternalSources externalSources)
	{
		var game =  new Models.Game()
		{
			Name = igdbGame.Game!.Name ?? string.Empty,
			FirstReleaseDate = igdbGame.Game.FirstReleaseDate,
			Storyline = igdbGame.Game.Storyline,
			Summary = igdbGame.Game.Summary,
			GameTypeId = igdbGame.Game.GameType?.Id,
			CoverId = igdbGame.Game.Cover?.ImageId,
			IgdbId = igdbGame.Game.Id,
			GameSource = new GameSource
			{
				SourceType = GameSourceType.IgdbSync,
			},
			GameOnStorefronts = externalSources.ExternalSourceList
				.GroupBy(source => source.GameSourceId)
				.Select(g => g.Count() > 1
					? g.FirstOrDefault(source => source.Uid == igdbGame.Uid) ?? g.First()
					: g.First())
				.Select(source => new GameOnStorefront
				{
					StorefrontGameId = source.Uid,
					StorefrontId = storefrontMapper.MapReverse(source.GameSourceId)
				}).ToList()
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

