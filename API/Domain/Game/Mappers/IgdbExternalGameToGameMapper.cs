using API.Data.Converters;
using API.Domain.Company.Filters;
using API.Domain.Company.Services;
using API.Domain.Franchise.Filters;
using API.Domain.Franchise.Services;
using API.Domain.Game.Models.Sync;
using API.Domain.GameSource.Models;
using API.Domain.Storefront.Mappers;
using IGDB.Client.Models.IgdbEntities;
using IGDB.Client.Models.Sync;

namespace API.Domain.Game.Mappers;

public class IgdbExternalGameToGameMapper(
	IStorefrontIdToIgdbStorefrontMapper storefrontMapper,
	IAlreadySyncedCompanyFilter companyFilter,
	IAlreadySyncedFranchiseFilter franchiseFilter,
	ICompanyService companyService,
	IFranchiseService franchiseService,
	IMapper<IGDB.Client.Models.IgdbEntities.InvolvedCompany, InvolvedCompany.Models.InvolvedCompany>
		involvedCompanyMapper,
	IMapper<IGDB.Client.Models.IgdbEntities.Company, Company.Models.Company> companyMapper,
	IMapper<IGDB.Client.Models.IgdbEntities.Franchise, Franchise.Models.Franchise> franchiseMapper
)
{
	private readonly Dictionary<long, long> _igdbCompanyIdToCompanyIdMap = new();
	private readonly Dictionary<long, long> _igdbFranchiseIdToFranchiseIdMap = new();

	public async Task<IEnumerable<OutsideGameMapResult>> MapListAsync(IEnumerable<ExternalGame> igdbGames,
		List<GameWithExternalSources> externalSourceList)
	{
		var externalGames = igdbGames as ExternalGame[] ?? igdbGames.ToArray();

		await SetCompanyDict(externalGames);
		await SetFranchiseDict(externalGames);

		var tasks = externalGames.Select(g =>
			MapAsync(g, externalSourceList.FirstOrDefault(es => es.GameId == g.Game!.Id))
		);

		return await Task.WhenAll(tasks);
	}

	private async Task<OutsideGameMapResult> MapAsync(ExternalGame igdbGame, GameWithExternalSources? externalSources)
	{
		var game = new Models.Game()
		{
			Name = igdbGame.Game!.Name ?? string.Empty,
			FirstReleaseDate = igdbGame.Game.FirstReleaseDate,
			Storyline = igdbGame.Game.Storyline,
			Summary = igdbGame.Game.Summary,
			GameTypeId = igdbGame.Game.GameType?.Id,
			CoverId = igdbGame.Game.Cover?.ImageId,
			IgdbId = igdbGame.Game.Id,
			GameSource = new GameSource.Models.GameSource { SourceType = GameSourceType.IgdbSync },
			GameOnStorefronts = externalSources is not null
				? GetGameOnStorefrontList(externalSources.ExternalSourceList, igdbGame.Uid!)
				: [],
			AgeRatings = GetAgeRatings(igdbGame),
			Websites = GetWebsites(igdbGame),
			InvolvedCompanies = igdbGame.Game.InvolvedCompanies != null
				? GetInvolvedCompanies(igdbGame.Game.InvolvedCompanies)
				: [],
			FranchiseId = igdbGame.Game.Franchise?.Id != null
				? GetFranchiseId(igdbGame.Game.Franchise.Id)
				: null,
		};

		if (igdbGame.Game.Genres is not null)
		{
			game.GenreIds = igdbGame.Game.Genres.Select(g => g.Id).ToArray();
		}

		if (igdbGame.Game.Themes is not null)
		{
			game.ThemeIds = igdbGame.Game.Themes.Select(t => t.Id).ToArray();
		}

		if (igdbGame.Game.LanguageSupports is not null)
		{
			game.LanguageSupports = igdbGame.Game.LanguageSupports
				.Select(ls => new LanguageSupport.Models.LanguageSupport()
				{
					LanguageId = ls.Language!.Id,
					LanguageSupportTypeId = ls.LanguageSupportType!.Id
				})
				.ToList();
		}

		return new OutsideGameMapResult(game, igdbGame.Uid!);
	}

	private List<InvolvedCompany.Models.InvolvedCompany> GetInvolvedCompanies(
		List<IGDB.Client.Models.IgdbEntities.InvolvedCompany> involvedCompanies)
	{
		return involvedCompanies.Select(x =>
		{
			var involvedCompany = involvedCompanyMapper.Map(x);

			involvedCompany.CompanyId = _igdbCompanyIdToCompanyIdMap[x.Company!.Id];

			return involvedCompany;
		}).ToList();
	}

	private List<GameOnStorefront.Models.GameOnStorefront> GetGameOnStorefrontList(
		IEnumerable<GameExternalGameSource> gameExternalGameSourceList, string externalGameId)
	{
		return gameExternalGameSourceList.GroupBy(source => source.GameSourceId)
			.Select(g => g.Count() > 1
				? g.FirstOrDefault(source => source.Uid == externalGameId) ?? g.First()
				: g.First())
			.Select(source => new GameOnStorefront.Models.GameOnStorefront
			{
				StorefrontGameId = source.Uid,
				StorefrontId = storefrontMapper.MapReverse(source.GameSourceId)
			}).ToList();
	}

	private async Task SetCompanyDict(IEnumerable<ExternalGame> externalGames)
	{
		var involvedCompanies = externalGames
			.Where(x => x.Game!.InvolvedCompanies != null)
			.SelectMany(g => g.Game!.InvolvedCompanies!)
			.ToList();
		await CreateMissingCompanies(involvedCompanies);

		var savedCompanies = await companyService.ListAsync(involvedCompanies.Select(x => x.Company!.Id).ToList());

		foreach (var savedCompany in savedCompanies)
		{
			if (_igdbCompanyIdToCompanyIdMap.ContainsKey(savedCompany.IgdbId!.Value))
				continue;

			_igdbCompanyIdToCompanyIdMap.Add(savedCompany.IgdbId!.Value, savedCompany.Id);
		}
	}

	private async Task SetFranchiseDict(IEnumerable<ExternalGame> externalGames)
	{
		var franchises = externalGames
			.Where(x => x.Game!.Franchise != null)
			.Select(g => g.Game!.Franchise!)
			.ToList();

		await CreateMissingFranchises(franchises);

		var savedFranchises = await franchiseService.ListAsync(franchises.Select(x => x.Id).ToList());

		foreach (var savedFranchise in savedFranchises)
		{
			if (_igdbFranchiseIdToFranchiseIdMap.ContainsKey(savedFranchise.IgdbId!.Value))
				continue;

			_igdbFranchiseIdToFranchiseIdMap.Add(savedFranchise.IgdbId!.Value, savedFranchise.Id);
		}
	}

	private async Task CreateMissingCompanies(List<IGDB.Client.Models.IgdbEntities.InvolvedCompany> involvedCompanies)
	{
		var missingIgdbCompanies = await companyFilter
			.Filler(involvedCompanies.Select(ic => ic.Company!)
				.DistinctBy(x => x.Id)
				.ToList());

		var companiesToCreate = missingIgdbCompanies.Select(companyMapper.Map).ToList();
		await companyService.CreateManyAsync(companiesToCreate);
	}

	private async Task CreateMissingFranchises(List<IGDB.Client.Models.IgdbEntities.Franchise> franchises)
	{
		var missingIgdbFranchises = await franchiseFilter
			.Filler(franchises.DistinctBy(x => x.Id).ToList());

		var franchisesToCreate = missingIgdbFranchises.Select(franchiseMapper.Map).ToList();
		await franchiseService.CreateManyAsync(franchisesToCreate);
	}

	private long GetFranchiseId(long igdbFranchiseId)
	{
		return _igdbFranchiseIdToFranchiseIdMap[igdbFranchiseId];
	}

	private List<AgeRating.Models.AgeRating> GetAgeRatings(ExternalGame igdbGame)
	{
		if (igdbGame.Game!.AgeRatings is null)
			return [];

		List<AgeRating.Models.AgeRating> output = [];

		foreach (var igdbAgeRating in igdbGame.Game!.AgeRatings)
		{
			var ageRating = new AgeRating.Models.AgeRating
			{
				IgdbId = igdbAgeRating.Id,
				Synopsis = igdbAgeRating.Synopsis,
				AgeRatingOrganizationId = igdbAgeRating.Organization?.Id,
				AgeRatingCategoryId = igdbAgeRating.RatingCategory?.Id,
				DescriptionIds = igdbAgeRating.RatingContentDescriptions is not null
					? igdbAgeRating.RatingContentDescriptions.Select(rcd => rcd.Id).ToList()
					: []
			};

			output.Add(ageRating);
		}

		return output;
	}

	private List<GameWebsite.Models.GameWebsite> GetWebsites(ExternalGame igdbGame)
	{
		if (igdbGame.Game!.Websites is null)
			return [];

		List<GameWebsite.Models.GameWebsite> output = [];

		foreach (var igdbWebsite in igdbGame.Game.Websites)
		{
			var website = new GameWebsite.Models.GameWebsite
			{
				IgdbId = igdbWebsite.Id,
				Trusted = igdbWebsite.Trusted ?? false,
				Url = igdbWebsite.Url!,
				TypeId = igdbWebsite.Type!.Id,
			};

			output.Add(website);
		}


		return output;
	}
}