using IGDB.Models;

namespace IGDB.Client;

public interface IIgdbClient
{
	public Task<List<TEntity>> QueryAsync<TEntity>(IIgdbQueryBuilder query) where TEntity : BaseIgdbEntity;

	public Task<List<TEntity>> ChunkedQueryAsync<TEntity>(List<IIgdbQueryBuilder> queries) where TEntity : BaseIgdbEntity;
}