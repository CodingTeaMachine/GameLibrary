using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Company.Models;

[Index(nameof(IgdbId), IsUnique = true)]
public class Company : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	[MaxLength(255)]
	public required string Name { get; set; }

	[MaxLength(255)]
	public required string Slug { get; set; }

	public ICollection<CompanyWebsite.Models.CompanyWebsite> Websites { get; set; } = [];

	public ICollection<InvolvedCompany.Models.InvolvedCompany> InvolvedCompanies { get; set; } = [];
}