using System.ComponentModel.DataAnnotations;
using API.Data.DatabaseConstraints;

namespace API.Domain.LibraryProvider.Models;

public class LibraryProvider : IDbRecord, ISoftDelete
{
	public int Id { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	[MaxLength(255)]
	[Required]
	public required string Name { get; set; }


	public ICollection<LibraryProviderConnection.Models.LibraryProviderConnection> LibraryProviderConnections
	{
		get;
		set;
	} = [];

	public DateTime? DeletedAt { get; set; }
	public bool IsDeleted { get; set; }
}