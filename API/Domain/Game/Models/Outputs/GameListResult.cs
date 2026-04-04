namespace API.Domain.Game.Models.Outputs;

public record GameListResult(
	long Id,
	string Name,
	string? CoverUrl,
	List<long> StorefrontIdList
);