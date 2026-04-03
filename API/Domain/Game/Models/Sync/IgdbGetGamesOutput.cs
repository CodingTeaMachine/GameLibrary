namespace API.Domain.Game.Models.Sync;

public record IgdbGetGamesOutput
{
	public IEnumerable<OutsideGameMapResult> FoundGames { get; set; } = [];
	public IEnumerable<string> FoundGameIds { get; set; } = [];
	public IEnumerable<string> NotFoundGameIds { get; set; } = [];
}