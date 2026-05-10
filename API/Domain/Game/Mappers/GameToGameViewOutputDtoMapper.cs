using API.Domain.AgeRating.Mappers;
using API.Domain.Company.Mappers;
using API.Domain.Franchise.Mappers;
using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Resolvers;
using API.Domain.Genre.Mappers;
using API.Domain.LanguageSupportType.Mappers;
using API.Domain.LanguageSupportType.Models;
using API.Domain.Theme.Mappers;
using Riok.Mapperly.Abstractions;
using GameWebsiteToGameWebsiteOutputDtoMapper = API.Domain.GameWebsite.Mappers.GameWebsiteToGameWebsiteOutputDtoMapper;

namespace API.Domain.Game.Mappers;

[Mapper]
public partial class GameToGameViewOutputDtoMapper(
	ICoverImageUrlResolver coverImageUrlResolver,
	CompanyToCompanyOutputDtoMapper companyMapper,
	GenreToGenreOutputDtoMapper genreMapper,
	FranchiseToFranchiseOutputDtoMapper franchiseMapper,
	ThemeToThemeOutputDtoMapper themeMapper,
	AgeRatingToAgeRatingOutputDtoMapper ageRatingMapper,
	GameWebsiteToGameWebsiteOutputDtoMapper gameWebsiteMapper,
	IgdbLanguageSupportTypeToLanguageSupportTypeOutputDtoMapper languageSupportTypeMapper)
{
	[UseMapper]
	private readonly GenreToGenreOutputDtoMapper _genreMapper = genreMapper;

	[UseMapper]
	private readonly FranchiseToFranchiseOutputDtoMapper _franchiseMapper = franchiseMapper;

	[UseMapper]
	private readonly ThemeToThemeOutputDtoMapper _themeMapper = themeMapper;

	[UseMapper]
	private readonly AgeRatingToAgeRatingOutputDtoMapper _ageRatingMapper = ageRatingMapper;

	[UseMapper]
	private readonly GameWebsiteToGameWebsiteOutputDtoMapper _gameWebsiteMapper = gameWebsiteMapper;

	[MapperIgnoreSource(nameof(Models.Game.Slug))]
	[MapperIgnoreSource(nameof(Models.Game.Storyline))]
	[MapperIgnoreSource(nameof(Models.Game.GameSource))]
	[MapperIgnoreSource(nameof(Models.Game.Screenshots))]
	[MapperIgnoreSource(nameof(Models.Game.GameOnStorefronts))]
	[MapperIgnoreSource(nameof(Models.Game.InvolvedCompanies))]
	[MapperIgnoreSource(nameof(Models.Game.LanguageSupports))]
	[MapperIgnoreSource(nameof(Models.Game.GameTypeId))]
	[MapperIgnoreSource(nameof(Models.Game.GameType))]
	[MapperIgnoreSource(nameof(Models.Game.GenreIds))]
	[MapperIgnoreSource(nameof(Models.Game.ThemeIds))]
	[MapperIgnoreSource(nameof(Models.Game.IgdbId))]
	[MapperIgnoreSource(nameof(Models.Game.CoverId))]
	[MapperIgnoreSource(nameof(Models.Game.FranchiseId))]
	[MapperIgnoreSource(nameof(Models.Game.IgdbId))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.CoverUrl))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.AvailableStorefrontIds))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Publishers))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.LanguageSupports))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Developers))]
	[MapProperty(nameof(Models.Game.FirstReleaseDate), nameof(GameViewOutputDto.ReleaseDate))]
	private partial GameViewOutputDto ToDtoCore(Models.Game game);

	public GameViewOutputDto ToDto(Models.Game game)
	{
		var dto = ToDtoCore(game);

		var publishers = game.InvolvedCompanies.Where(x => x.IsPublisher).Select(x => x.Company).ToList();
		var developers = game.InvolvedCompanies.Where(x => x.IsDeveloper).Select(x => x.Company).ToList();

		Dictionary<long, List<LanguageSupportTypeOutputDto>> languageSupports = game.LanguageSupports
			.GroupBy(ls => ls.LanguageId)
			.ToDictionary(g => g.Key,
				g => g.Select(ls => languageSupportTypeMapper.ToDto(ls.LanguageSupportType)).ToList());

		return dto with
		{
			CoverUrl = coverImageUrlResolver.GetImageUrl(game.CoverId),
			AvailableStorefrontIds = game.GameOnStorefronts.Select(x => x.StorefrontId).ToList(),
			Publishers = companyMapper.ToDtoList(publishers),
			Developers = companyMapper.ToDtoList(developers),
			LanguageSupports = languageSupports
		};
	}
}