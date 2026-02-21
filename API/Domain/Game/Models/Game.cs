using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using API.Domain.Game.Subdomain.GameScreenshot.Models;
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
	
	public ulong[] GenreIds { get; set; } = [];
	public List<Genre> Genres => GenreConst.All.Where(g => GenreIds.Contains(g.Id)).ToList();
	
	public ulong? GameTypeId { get; set; }
	public GameType? GameType => GameTypeConst.All.FirstOrDefault(gt => gt.Id == GameTypeId);
	
	[MaxLength(64)]
	public string? CoverId { get; set; }
	
	public List<LanguageSupport> LanguageSupports { get; set; } = [];
	
	public ulong[] ThemeIds { get; set; } = [];
	public IEnumerable<Theme> Themes => ThemeConst.All.Where(t => ThemeIds.Contains(t.Id));
	
	public IEnumerable<GameScreenshot> Screenshots { get; set; } = [];
}