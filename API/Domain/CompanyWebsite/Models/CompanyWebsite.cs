using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using DbCommon.BaseModels;
using IGDB.Client.Models.ConstantTables;
using IGDB.Client.Models.IgdbEntities;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.CompanyWebsite.Models;

[Index(nameof(IgdbId), IsUnique = true)]
public class CompanyWebsite : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	public bool Trusted { get; set; }

	[MaxLength(1024)]
	public required string Url { get; set; }

	public long TypeId { get; set; }

	[NotMapped]
	public WebsiteType? Type => WebsiteTypeConst.All.FirstOrDefault(wt => wt.Id == TypeId);

	public long CompanyId { get; set; }
	public Company.Models.Company Company { get; set; } = null!;
}