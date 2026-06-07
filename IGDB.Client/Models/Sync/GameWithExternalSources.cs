namespace IGDB.Client.Models.Sync;

public record GameWithExternalSources
{
	public long GameId { get; init; }
	public IEnumerable<GameExternalGameSource> ExternalSourceList { get; init; } = [];
}