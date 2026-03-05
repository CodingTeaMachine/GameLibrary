
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameScreenshot.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using DbCommon.BaseModels;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;
using LanguageSupport = API.Domain.Game.Subdomain.LanguageSupport.Models.LanguageSupport;

namespace API.Domain.Game.Models;

public class Game : BaseEntity
{
	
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
	
	public long[] GenreIds { get; set; } = [];
	
	[NotMapped]
	public List<Genre> Genres => GenreConst.All.Where(g => GenreIds.Contains(g.Id)).ToList();
	
	public long? GameTypeId { get; set; }
	
	[NotMapped]
	public GameType? GameType => GameTypeConst.All.FirstOrDefault(gt => gt.Id == GameTypeId);
	
	[MaxLength(64)]
	public string? CoverId { get; set; }
	public List<LanguageSupport> LanguageSupports { get; set; } = [];
	
	public long[] ThemeIds { get; set; } = [];
	public IEnumerable<Theme> Themes => ThemeConst.All.Where(t => ThemeIds.Contains(t.Id));
	
	public ICollection<GameScreenshot> Screenshots { get; set; } = [];
	
	public ICollection<GameOnStorefront> GameOnStorefronts { get; set; } = [];
	
	public required GameSource GameSource { get; set; }
	
	public long? IgdbId { get; set; }
}