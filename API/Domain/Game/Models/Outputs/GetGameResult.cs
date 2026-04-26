namespace API.Domain.Game.Models.Outputs;

public record GetGameResult
{
	public long Id { get; set; }
	public required string Name { get; set; }
	public string? CoverUrl { get; set; }
	public string? Summary { get; set; }
	public List<long> AvailableStorefrontIds { get; set; } = [];
};