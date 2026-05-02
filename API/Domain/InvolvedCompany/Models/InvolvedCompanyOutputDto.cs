using API.Domain.Company.Models;
using DbCommon.BaseModels;

namespace API.Domain.InvolvedCompany.Models;

public record InvolvedCompanyOutputDto : BaseDbEntityDto
{
	public long CompanyId { get; set; }
	public required CompanyOutputDto Company { get; set; }
	public bool IsDeveloper { get; set; }
	public bool IsPublisher { get; set; }
	public bool IsPorter { get; set; }
	public bool IsSupporter { get; set; }
}