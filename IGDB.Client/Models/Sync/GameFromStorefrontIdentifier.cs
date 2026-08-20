namespace IGDB.Client.Models.Sync;

public record GameFromStorefrontIdentifier
{
	public required string GameId { get; init; }
	public required string GameName { get; init; }
}