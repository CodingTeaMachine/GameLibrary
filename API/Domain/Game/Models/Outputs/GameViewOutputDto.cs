using API.Domain.AgeRating.Models;
using API.Domain.Company.Models;
using API.Domain.Franchise.Models;
using API.Domain.GameWebsite.Models;
using API.Domain.Genre.Models;
using API.Domain.LanguageSupportType.Models;
using API.Domain.Theme.Models;
using DbCommon.BaseModels;

namespace API.Domain.Game.Models.Outputs;

public record GameViewOutputDto : BaseDbEntityDto
{
	public required string Name { get; init; }
	public string? CoverUrl { get; init; }
	public string? Summary { get; init; }
	public List<long> AvailableStorefrontIds { get; set; } = [];

	// META
	public DateTimeOffset? ReleaseDate { get; init; }
	public List<CompanyOutputDto> Publishers { get; init; } = [];
	public List<CompanyOutputDto> Developers { get; init; } = [];
	public FranchiseOutputDto? Franchise { get; init; }
	public List<GenreOutputDto> Genres { get; init; } = [];
	public List<ThemeOutputDto> Themes { get; init; } = [];
	public List<AgeRatingOutputDto> AgeRatings { get; init; } = [];
	public Dictionary<long, List<LanguageSupportTypeOutputDto>> LanguageSupports { get; init; } = [];
	public List<GameWebsiteOutputDto> Websites { get; init; } = [];
};