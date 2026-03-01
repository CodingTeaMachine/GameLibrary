using IGDB.Models;

namespace IGDB.Client;

public interface IIgdbClient
{
	public Task<IEnumerable<TEntity>> QueryAsync<TEntity>(IIgdbQueryBuilder query) where TEntity : BaseIgdbEntity;

	public Task<IEnumerable<TEntity>> ChunkedQueryAsync<TEntity>(IEnumerable<IIgdbQueryBuilder> queries) where TEntity : BaseIgdbEntity;
}