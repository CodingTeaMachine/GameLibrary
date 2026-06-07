using IGDB.Client.Models;
using IGDB.Client.Models.Helpers;

namespace IGDB.Client.Client;

public interface IIgdbClient
{
	public Task<IEnumerable<TEntity>> QueryAsync<TEntity>(IIgdbQueryBuilder query) where TEntity : BaseIgdbEntity;

	public Task<IEnumerable<TEntity>> ChunkedQueryAsync<TEntity>(IEnumerable<IIgdbQueryBuilder> queries)
		where TEntity : BaseIgdbEntity;

	Task<Stream> GetImageStreamAsync(string imageId, ImageSize imageSize);
}