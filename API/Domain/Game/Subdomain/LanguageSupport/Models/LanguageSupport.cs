using DbCommon.BaseModels;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;

namespace API.Domain.Game.Subdomain.LanguageSupport.Models;

public class LanguageSupport : BaseEntity
{
	public int GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;
	public ulong LanguageId { get; set; }
	public Language Language => LanguageConst.All.First(l => l.Id == LanguageId);
	
	public ulong LanguageSupportTypeId { get; set; }
	public LanguageSupportType LanguageSupportType => LanguageSupportTypeConst.All.First(lts => lts.Id == LanguageSupportTypeId);
}