using System.ComponentModel.DataAnnotations;
using API.Data.BaseDbEntities;

namespace API.Domain.Game.Models;

public class Game : BaseEntity
{
	[Required]
	[MaxLength(255)]
	public required string Name { get; set; }
}