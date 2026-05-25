namespace API.Domain.Game.Models.Sync;

public record SyncUpdate(
	SyncStatus Status,
	int TotalProgress,
	int StorefrontProgress,
	long StorefrontId,
	string? Message = null);