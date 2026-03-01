using System.ComponentModel.DataAnnotations;
using DbCommon.BaseModels;

namespace API.Domain.Game.Subdomain.GameScreenshot.Models;

public class GameScreenshot : BaseEntity
{
	public long GameId { get; set; }
	public Game.Models.Game Game { get; set; } = null!;

	[MaxLength(64)]
	public required string Slug { get; set; }
}