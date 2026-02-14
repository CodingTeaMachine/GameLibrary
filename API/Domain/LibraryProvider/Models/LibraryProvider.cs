using System.ComponentModel.DataAnnotations;
using API.Data.DatabaseConstraints;

namespace API.Domain.LibraryProvider.Models;

public class LibraryProvider : BaseEntity
{
	[MaxLength(255)]
	[Required]
	public required string Name { get; set; }
	
	public ICollection<LibraryProviderConnection.Models.LibraryProviderConnection> LibraryProviderConnections
	{ get; set; } = [];
}