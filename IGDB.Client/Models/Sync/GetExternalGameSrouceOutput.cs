namespace IGDB.Client.Models.Sync;

public record GameExternalGameSource
{
	public string Uid { get; init; }
	public long GameSourceId { get; init; }
}