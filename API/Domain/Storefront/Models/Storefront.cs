using System.ComponentModel.DataAnnotations;
using API.Domain.Game.Subdomain.GameOnStorefront.Models;
using API.Domain.Game.Subdomain.GameSource.Models;
using API.Domain.User.SyncLibraryEvent.Models;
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
	
	public ICollection<GameOnStorefront> GameOnStorefronts { get; set; } = [];
	
	public ICollection<GameSource> GamesFromStorefront { get; set; } = [];
	
	public ICollection<SyncLibraryEvent> SyncLibraryEvents { get; set; } = [];

}