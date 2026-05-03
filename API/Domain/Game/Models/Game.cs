using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameScreenshot.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using DbCommon.BaseModels;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;
using Microsoft.EntityFrameworkCore;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Models;

[Index(nameof(IgdbId), IsUnique = true)]
public class Game : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	[Required]
	[MaxLength(255)]
	public required string Name { get; set; }

	public DateTimeOffset? FirstReleaseDate { get; set; }

	[MaxLength(255)]
	public string? Slug { get; set; }

	[Column(TypeName = "text")]
	public string? Storyline { get; set; }

	[Column(TypeName = "text")]
	public string? Summary { get; set; }

	[MaxLength(64)]
	public string? CoverId { get; set; }


	public required GameSource GameSource { get; set; }

	public List<LanguageSupport> LanguageSupports { get; set; } = [];

	public List<GameScreenshot> Screenshots { get; set; } = [];

	public List<GameOnStorefront> GameOnStorefronts { get; set; } = [];

	public List<InvolvedCompany.Models.InvolvedCompany> InvolvedCompanies { get; set; } = [];

	public long? FranchiseId { get; set; }
	public Franchise.Models.Franchise? Franchise { get; set; }

	// These are fields where the model is not actually stored in the database, just in a const object

	public long[] GenreIds { get; set; } = [];

	[NotMapped]
	public List<IGDB.Models.IgdbEntities.Genre> Genres => GenreConst.All.Where(g => GenreIds.Contains(g.Id)).ToList();

	public long? GameTypeId { get; set; }

	[NotMapped]
	public GameType? GameType => GameTypeConst.All.FirstOrDefault(gt => gt.Id == GameTypeId);

	public long[] ThemeIds { get; set; } = [];

	[NotMapped]
	public IEnumerable<IGDB.Models.IgdbEntities.Theme> Themes => ThemeConst.All.Where(t => ThemeIds.Contains(t.Id));
}