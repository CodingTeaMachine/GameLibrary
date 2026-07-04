namespace API.Domain.StorefrontConnection.Services;

public interface IStorefrontConnectionService
{
	public Task CreateAsync(Models.StorefrontConnection storefrontConnection);
	public Task UpdateAsync(long id, Models.StorefrontConnection storefrontConnection);

	public Task<Models.StorefrontConnection?> GetByUserAndStorefrontId(string userId, long storefrontId);

	public Task<IEnumerable<Models.StorefrontConnection>> GetAllByUser(string userId);
}