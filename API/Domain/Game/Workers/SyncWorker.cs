using API.Domain.Game.Models.Sync;
using API.Domain.Game.Queues;
using API.Domain.Game.Services.Sync;
using API.Domain.Game.Stores;
using API.Domain.Storefront;
using API.Domain.StorefrontConnection.Services;
using API.Domain.User.SyncLibraryEvent.Models;
using API.Domain.User.SyncLibraryEvent.Services;

namespace API.Domain.Game.Workers;

public partial class SyncWorker(
	ISyncJobQueue queue,
	ISyncJobStore store,
	IServiceScopeFactory scopeFactory,
	ILogger<SyncWorker> logger) : BackgroundService
{
	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		await foreach (SyncJob job in queue.ReadAllAsync(stoppingToken))
		{
			await using var scope = scopeFactory.CreateAsyncScope();
			var syncLibraryService = scope.ServiceProvider.GetRequiredService<ISyncLibraryService>();
			var syncLibraryEventService = scope.ServiceProvider.GetRequiredService<ISyncLibraryEventService>();

			var syncEvent = new SyncLibraryEvent
			{
				UserId = job.UserId,
				StartTime = DateTime.UtcNow,
				StorefrontId = job.StorefrontId,
			};

			try
			{
				await store.PushAsync(job.JobId, new SyncUpdate(SyncStatus.Running, 0, 0, job.StorefrontId));

				if (job.StorefrontId == Storefronts.All)
				{
					var storefrontConnectionService =
						scope.ServiceProvider.GetRequiredService<IStorefrontConnectionService>();

					var connectedStorefronts = await storefrontConnectionService.GetAllByUser(job.UserId);
					var connectedStorefrontIds = connectedStorefronts.Select(x => x.StorefrontId).ToList();

					await SyncAllStorefronts(syncLibraryService, job, connectedStorefrontIds, stoppingToken);
				}
				else
				{
					await RunSingleStorefront(syncLibraryService, job, stoppingToken);
				}

				syncEvent.EndTime = DateTime.UtcNow;
				syncEvent.SyncResult = SyncResult.Succeeded;
				await syncLibraryEventService.CreateAsync(syncEvent);

				await store.PushAsync(job.JobId, new SyncUpdate(SyncStatus.Done, 100, 100, job.StorefrontId));
			}
			catch (Exception e)
			{
				logger.LogError("Error syncing games: {Message}\n{StackTrace}", e.Message, e.StackTrace);

				syncEvent.EndTime = DateTime.UtcNow;
				syncEvent.SyncResult = SyncResult.Failed;
				await syncLibraryEventService.CreateAsync(syncEvent);

				await store.PushAsync(job.JobId, new SyncUpdate(SyncStatus.Failed, 0, 0, job.StorefrontId, e.Message));
			}
		}
	}

	private async Task SyncAllStorefronts(ISyncLibraryService syncLibraryService, SyncJob job, List<long> storefrontIds,
		CancellationToken stoppingToken)
	{
		for (var i = 0; i < storefrontIds.Count; i++)
		{
			var storefrontId = storefrontIds[i];
			var completedStorefronts = i;

			var progress = new Progress<int>(storefrontPercent =>
			{
				var totalProgress =
					(int)((completedStorefronts + storefrontPercent / 100f) / storefrontIds.Count * 100);

				store.PushAsync(job.JobId, new SyncUpdate(
					SyncStatus.Running,
					TotalProgress: totalProgress,
					StorefrontProgress: storefrontPercent,
					StorefrontId: storefrontId));
			});

			LogSyncingAllGamesForStorefrontStorefrontid(storefrontId);
			await syncLibraryService.SyncAsync(job.UserId, storefrontId, progress, stoppingToken);
		}
	}

	private async Task RunSingleStorefront(ISyncLibraryService syncLibraryService, SyncJob job,
		CancellationToken stoppingToken)
	{
		LogSyncingGamesForStorefrontStorefrontid(job.StorefrontId);

		var progress = new Progress<int>(percent =>
			store.PushAsync(job.JobId, new SyncUpdate(SyncStatus.Running, percent, percent, job.StorefrontId)));

		await syncLibraryService.SyncAsync(job.UserId, job.StorefrontId, progress, stoppingToken);
	}

	[LoggerMessage(LogLevel.Information, "Syncing all games for storefront {StorefrontId}")]
	partial void LogSyncingAllGamesForStorefrontStorefrontid(long storefrontId);

	[LoggerMessage(LogLevel.Information, "Syncing games for storefront {StorefrontId}")]
	partial void LogSyncingGamesForStorefrontStorefrontid(long storefrontId);
}