using API.Domain.Company.Models;
using API.Domain.Franchise.Models;
using API.Domain.Genre.Models;
using API.Domain.Theme.Models;
using DbCommon.BaseModels;
using IGDB.Models.IgdbEntities;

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
	public List<AgeRating> AgeRatings { get; init; } = [];
	public List<GameLocalization> Localizations { get; init; } = [];
	public List<Website> Websites { get; init; } = [];
};