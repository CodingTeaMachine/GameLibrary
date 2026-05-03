using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;

namespace API.Domain.Franchise.Models;

public class Franchise : BaseEntity, IIGdbRelatedRecord
{
	public long? IgdbId { get; set; }

	[MaxLength(255)]
	public required string Name { get; set; }

	[MaxLength(255)]
	public required string Slug { get; set; }

	public List<Game.Models.Game> Games { get; set; } = [];
}