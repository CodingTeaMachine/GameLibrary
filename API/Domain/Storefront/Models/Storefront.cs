using System.ComponentModel.DataAnnotations;
using API.Data.BaseDbEntities;
using API.Domain.StorefrontConnection.Models;

namespace API.Domain.Storefront.Models;

public class Storefront : BaseEntity
{
	[MaxLength(255)]
	[Required]
	public required string Name { get; set; }
	
	[MaxLength(255)]
	[Required]
	public required string UrlName { get; set; }
	
	public ICollection<StorefrontConnection.Models.StorefrontConnection> StorefrontConnections
	{ get; set; } = [];
}