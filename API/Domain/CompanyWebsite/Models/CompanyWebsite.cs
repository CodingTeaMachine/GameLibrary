using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DbCommon.BaseModels;
using IGDB.Models.ConstantTables;
using IGDB.Models.IgdbEntities;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.CompanyWebsite.Models;

[Index(nameof(IgdbId), IsUnique = true)]
public class CompanyWebsite : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	public bool Trusted { get; set; }

	[MaxLength(1024)]
	public required string Url { get; set; }

	public long? WebsiteTypeId { get; set; }

	[NotMapped]
	public WebsiteType? WebsiteType => WebsiteTypeConst.All.FirstOrDefault(wt => wt.Id == WebsiteTypeId);

	public long CompanyId { get; set; }
	public Company.Models.Company Company { get; set; }
}