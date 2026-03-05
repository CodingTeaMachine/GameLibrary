using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;

namespace API.Domain.User.SyncLibraryEvent.Models;

public class SyncLibraryEvent : BaseEntity
{
	[MaxLength(255)]
	public required string UserId { get; set; }

	public ApplicationUser.Models.ApplicationUser User { get; set; } = null!;
	
	public long StorefrontId { get; set; }
	public Storefront.Models.Storefront Storefront { get; set; } = null!;
	
	public SyncResult SyncResult { get; set; }
	
	public DateTime StartTime { get; set; }
	public DateTime EndTime { get; set; }
}