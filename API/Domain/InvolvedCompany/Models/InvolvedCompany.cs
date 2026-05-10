using DbCommon.BaseModels;

namespace API.Domain.InvolvedCompany.Models;

public class InvolvedCompany : BaseEntity
{
	public long CompanyId { get; set; }
	public long GameId { get; set; }

	public Company.Models.Company Company { get; set; } = null!;
	public Game.Models.Game Game { get; set; } = null!;

	public bool IsDeveloper { get; set; }
	public bool IsPublisher { get; set; }
	public bool IsPorter { get; set; }
	public bool IsSupporter { get; set; }
}