using System.Collections.Concurrent;
using API.Data.Converters.Configuration;
using Microsoft.Extensions.Options;

namespace API.Domain.Game.Services.Sync;

public class SyncCoverImageService(
	IOptions<ImageStorageConfiguration> imageStorageConfiguration,
	ILogger<SyncCoverImageService> logger
	) : ISyncCoverImageService
{
	private string CoverImagesPath => imageStorageConfiguration.Value.CoverImages;
	private static readonly ParallelOptions ParallelOptions = new() { MaxDegreeOfParallelism = 5 };
	
	public async Task<List<Models.Game>> SaveCoverImagesAsync(List<Models.Game> gameList, Func<Models.Game, Task<Stream>> streamProvider)
	{
		Directory.CreateDirectory(CoverImagesPath);

		var saved = new ConcurrentBag<Game.Models.Game>();

		await Parallel.ForEachAsync(gameList, ParallelOptions, async (game, cancelToken) =>
		{
			// If the game doesn't have a cover id, we can skip it
			if (string.IsNullOrEmpty(game.CoverId))
			{
				return;
			}
			
			var filePath = Path.Combine(CoverImagesPath, game.CoverId + ".jpg");
			
			// If the file already exists, we can skip it
			if (File.Exists(filePath))
			{
				saved.Add(game);
				return;
			}

			try
			{
				await using Stream imageStream = await streamProvider(game);
				await using var fileStream = File.Create(filePath);
				await imageStream.CopyToAsync(fileStream, cancelToken);
				saved.Add(game);
			}
			catch (Exception e)
			{
				logger.LogError(e, "Error saving cover image for id: {Id}", game.CoverId);
			}
		});

		return saved.ToList();
	}
}