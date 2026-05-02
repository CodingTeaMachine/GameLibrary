using API.Data.Converters;
using API.Domain.Company.Filters;
using API.Domain.Company.Services;
using API.Domain.Game.Models.Sync;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using API.Domain.Storefront.Mappers;
using IGDB.Models.IgdbEntities;
using IGDB.Models.Sync;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Mappers;

public class IgdbExternalGameToGameMapper(
	IStorefrontIdToIgdbStorefrontMapper storefrontMapper,
	IAlreadySyncedCompanyFilter companyFilter,
	ICompanyService companyService,
	IMapper<IGDB.Models.IgdbEntities.InvolvedCompany, InvolvedCompany.Models.InvolvedCompany> involvedCompanyMapper,
	IMapper<IGDB.Models.IgdbEntities.Company, Company.Models.Company> companyMapper
)
{
	private readonly Dictionary<long, long> _igdbCompanyIdToCompanyIdMap = new();

	public async Task<IEnumerable<OutsideGameMapResult>> MapListAsync(IEnumerable<ExternalGame> igdbGames,
		List<GameWithExternalSources> externalSourceList)
	{
		var externalGames = igdbGames as ExternalGame[] ?? igdbGames.ToArray();

		await SetCompanyDict(externalGames);

		return externalGames.Select(g => Map(g, externalSourceList.First(es => es.GameId == g.Game!.Id)));
	}

	private OutsideGameMapResult Map(ExternalGame igdbGame, GameWithExternalSources externalSources)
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
			GameSource = new GameSource { SourceType = GameSourceType.IgdbSync },
			GameOnStorefronts = GetGameOnStorefrontList(externalSources.ExternalSourceList, igdbGame.Uid!),
			InvolvedCompanies = igdbGame.Game.InvolvedCompanies != null
				? GetInvolvedCompaniesAsync(igdbGame.Game.InvolvedCompanies).ToList()
				: [],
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

	private IEnumerable<InvolvedCompany.Models.InvolvedCompany> GetInvolvedCompaniesAsync(
		List<IGDB.Models.IgdbEntities.InvolvedCompany> involvedCompanies)
	{
		return involvedCompanies.Select(x =>
		{
			var involvedCompany = involvedCompanyMapper.Map(x);

			involvedCompany.CompanyId = _igdbCompanyIdToCompanyIdMap[x.Company!.Id];

			return involvedCompany;
		});
	}

	private List<GameOnStorefront> GetGameOnStorefrontList(
		IEnumerable<GameExternalGameSource> gameExternalGameSourceList, string externalGameId)
	{
		return gameExternalGameSourceList.GroupBy(source => source.GameSourceId)
			.Select(g => g.Count() > 1
				? g.FirstOrDefault(source => source.Uid == externalGameId) ?? g.First()
				: g.First())
			.Select(source => new GameOnStorefront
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

	private async Task CreateMissingCompanies(List<IGDB.Models.IgdbEntities.InvolvedCompany> involvedCompanies)
	{
		var missingIgdbCompanies = await companyFilter
			.Filler(involvedCompanies.Select(ic => ic.Company!)
				.DistinctBy(x => x.Id)
				.ToList());

		var companiesToCreate = missingIgdbCompanies.Select(companyMapper.Map).ToList();
		await companyService.SaveManyAsync(companiesToCreate);
	}
}