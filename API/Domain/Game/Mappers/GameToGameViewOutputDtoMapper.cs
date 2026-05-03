using API.Domain.Company.Mappers;
using API.Domain.Franchise.Mappers;
using API.Domain.Game.Models.Outputs;
using API.Domain.Game.Resolvers;
using API.Domain.Genre.Mappers;
using API.Domain.Theme.Mappers;
using Riok.Mapperly.Abstractions;

namespace API.Domain.Game.Mappers;

[Mapper]
public partial class GameToGameViewOutputDtoMapper(
	ICoverImageUrlResolver coverImageUrlResolver,
	CompanyToCompanyOutputDtoMapper companyMapper,
	GenreToGenreOutputDtoMapper genreMapper,
	FranchiseToFranchiseOutputDtoMapper franchiseMapper,
	ThemeToThemeOutputDtoMapper themeMapper)
{
	[UseMapper]
	private readonly GenreToGenreOutputDtoMapper _genreMapper = genreMapper;

	[UseMapper]
	private readonly FranchiseToFranchiseOutputDtoMapper _franchiseMapper = franchiseMapper;

	[UseMapper]
	private readonly ThemeToThemeOutputDtoMapper _themeMapper = themeMapper;

	[MapperIgnoreSource(nameof(Models.Game.Slug))]
	[MapperIgnoreSource(nameof(Models.Game.Storyline))]
	[MapperIgnoreSource(nameof(Models.Game.GameSource))]
	[MapperIgnoreSource(nameof(Models.Game.LanguageSupports))]
	[MapperIgnoreSource(nameof(Models.Game.Screenshots))]
	[MapperIgnoreSource(nameof(Models.Game.GameOnStorefronts))]
	[MapperIgnoreSource(nameof(Models.Game.InvolvedCompanies))]
	[MapperIgnoreSource(nameof(Models.Game.GameTypeId))]
	[MapperIgnoreSource(nameof(Models.Game.GameType))]
	[MapperIgnoreSource(nameof(Models.Game.GenreIds))]
	[MapperIgnoreSource(nameof(Models.Game.ThemeIds))]
	[MapperIgnoreSource(nameof(Models.Game.IgdbId))]
	[MapperIgnoreSource(nameof(Models.Game.CoverId))]
	[MapperIgnoreSource(nameof(Models.Game.FranchiseId))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.CoverUrl))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.AvailableStorefrontIds))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Publishers))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Developers))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.AgeRatings))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Localizations))]
	[MapperIgnoreTarget(nameof(GameViewOutputDto.Websites))]
	[MapProperty(nameof(Models.Game.FirstReleaseDate), nameof(GameViewOutputDto.ReleaseDate))]
	private partial GameViewOutputDto ToDtoCore(Models.Game game);

	public GameViewOutputDto ToDto(Models.Game game)
	{
		var dto = ToDtoCore(game);

		var publishers = game.InvolvedCompanies.Where(x => x.IsPublisher).Select(x => x.Company).ToList();
		var developers = game.InvolvedCompanies.Where(x => x.IsDeveloper).Select(x => x.Company).ToList();

		return dto with
		{
			CoverUrl = coverImageUrlResolver.GetImageUrl(game.CoverId),
			AvailableStorefrontIds = game.GameOnStorefronts.Select(x => x.StorefrontId).ToList(),
			Publishers = companyMapper.ToDtoList(publishers),
			Developers = companyMapper.ToDtoList(developers),
		};
	}
}