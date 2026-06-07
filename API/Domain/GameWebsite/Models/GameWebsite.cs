using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DbCommon.BaseModels;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;

namespace API.Domain.GameWebsite.Models;

[Table("GameWebsites")]
public class GameWebsite : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	public bool Trusted { get; set; } = false;

	[MaxLength(2048)]
	public required string Url { get; set; }

	public long TypeId { get; set; }

	[NotMapped]
	public WebsiteType Type => WebsiteTypeConst.All.First(wt => wt.Id == TypeId);

	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;
}