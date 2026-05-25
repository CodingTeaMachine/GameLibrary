namespace API.Domain.Game.Models.Sync;

public record SyncJob(Guid JobId, string UserId, long StorefrontId);