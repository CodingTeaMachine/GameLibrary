using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;

namespace API.Domain.Storefront.Models;

public class Storefront : BaseEntity
{
	[MaxLength(255)]
	[Required]
	public required string Name { get; set; }
	
	[MaxLength(255)]
	[Required]
	public required string UrlName { get; set; }
	
	public ICollection<StorefrontConnection.Models.StorefrontConnection> StorefrontConnections { get; set; } = [];

	public StorefrontType LibraryType { get; set; } = StorefrontType.ManualOnly;
}