namespace API.Domain.Game.Models.Sync;

public record OutsideGameMapResult(
	Game Game,
	string OriginalGameId
);