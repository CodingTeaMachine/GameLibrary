using DbCommon.BaseModels;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;

namespace API.Domain.LanguageSupport.Models;

public class LanguageSupport : BaseEntity
{
	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;
	public long LanguageId { get; set; }
	public Language Language => LanguageConst.All.First(l => l.Id == LanguageId);

	public long LanguageSupportTypeId { get; set; }

	public IGDB.Client.Models.IgdbEntities.LanguageSupportType LanguageSupportType =>
		LanguageSupportTypeConst.All.First(lts => lts.Id == LanguageSupportTypeId);
}