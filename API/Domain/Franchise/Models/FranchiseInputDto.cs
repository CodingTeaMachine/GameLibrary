namespace API.Domain.Franchise.Models;

public record FranchiseInputDto
{
	public required string Name { get; set; }
	public required string Slug { get; set; }
	public long? IgdbId { get; set; }
}