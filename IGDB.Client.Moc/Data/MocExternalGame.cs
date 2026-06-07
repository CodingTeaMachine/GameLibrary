using Bogus;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Moc.Data;

public static class MocExternalGame
{
	public static ExternalGame GetFakeGame(string uid, long externalGameSourceId) => new()
	{
		Uid = uid,
		Game = GetFakeGame(),
		ExternalGameSource = GetFakeExternalGameSource(externalGameSourceId)
	};

	private static Game GetFakeGame()
	{
		Faker<Game> faker = new();

		faker.RuleFor(x => x.Id, f => f.Random.Int(1, 10000))
			.RuleFor(x => x.Name, f => f.Lorem.Word())
			.RuleFor(x => x.Slug, f => f.Lorem.Slug())
			.RuleFor(x => x.FirstReleaseDate, f => f.Date.PastOffset(20))
			.RuleFor(x => x.Storyline, f => f.Lorem.Paragraph())
			.RuleFor(x => x.Summary, f => f.Lorem.Sentence())
			.RuleFor(x => x.GameType, f => GameTypeConst.All.ElementAt(f.Random.Int(0, GameTypeConst.All.Count - 1)))
			.RuleFor(x => x.Cover, f => new Cover { ImageId = f.Random.Guid().ToString() })
			.RuleFor(x => x.Genres,
				f => f.Make(f.Random.Int(2, 5),
					() => GenreConst.All.ElementAt(f.Random.Int(0, GenreConst.All.Count - 1))).ToList())
			.RuleFor(x => x.Themes,
				f => f.Make(f.Random.Int(2, 5),
					() => ThemeConst.All.ElementAt(f.Random.Int(0, ThemeConst.All.Count - 1))).ToList())
			.RuleFor(x => x.Screenshots,
				f => f.Make(f.Random.Int(2, 8), () => new Screenshot { ImageId = f.Random.Guid().ToString() }).ToList())
			.RuleFor(x => x.LanguageSupports, f => f.Make(f.Random.Int(1, 3), () =>
				new LanguageSupport
				{
					Language = LanguageConst.All.ElementAt(f.Random.Int(1, LanguageConst.All.Count - 1)),
					LanguageSupportType =
						LanguageSupportTypeConst.All.ElementAt(f.Random.Int(1, LanguageSupportTypeConst.All.Count - 1))
				}
			))
			.RuleFor(x => x.InvolvedCompanies, f => f.Make(f.Random.Int(1, 3), () =>
				new InvolvedCompany
				{
					Developer = f.Random.Bool(), Publisher = f.Random.Bool(), Supporting = f.Random.Bool(),
					Porting = f.Random.Bool(),
					Company = new Company
					{
						Name = f.Company.CompanyName(),
						Slug = f.Lorem.Slug(),
						Websites =
						[
							new CompanyWebsite
							{
								Trusted = f.Random.Bool(),
								Url = f.Internet.Url(),
								Type = WebsiteTypeConst.All.ElementAt(f.Random.Int(1, WebsiteTypeConst.All.Count - 1))
							}
						]
					}
				}
			))
			.RuleFor(x => x.Franchise, f => new Franchise { Name = f.Lorem.Word(), Slug = f.Lorem.Slug() })
			.RuleFor(x => x.AgeRatings, f =>
			[
				new AgeRating
				{
					Id = f.Random.Int(1, 1000),
					Synopsis = f.Lorem.Sentence(),
					Organization =
						AgeRatingOrganizationConst.All.ElementAt(f.Random.Int(1,
							AgeRatingOrganizationConst.All.Count - 1)),
					RatingCategory =
						AgeRatingCategoryConst.All.ElementAt(f.Random.Int(1, AgeRatingCategoryConst.All.Count - 1)),
					RatingContentDescriptions = f.Make(f.Random.Int(1, 3),
						() => AgeRatingContentDescriptionV2Const.All.ElementAt(f.Random.Int(1,
							AgeRatingContentDescriptionV2Const.All.Count - 1))).ToList()
				}
			])
			.RuleFor(x => x.Websites, f =>
			[
				new Website
				{
					Id = f.Random.Int(1, 100),
					Url = f.Internet.Url(),
					Trusted = f.Random.Bool(),
					Type = WebsiteTypeConst.All.ElementAt(f.Random.Int(1, WebsiteTypeConst.All.Count - 1))
				}
			]);

		return faker.Generate();
	}

	private static ExternalGameSource GetFakeExternalGameSource(long externalGameSourceId)
	{
		return new ExternalGameSource
		{
			Id = externalGameSourceId,
		};
	}
}