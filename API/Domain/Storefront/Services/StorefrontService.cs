using API.Data;
using DbCommon.Repositories;

namespace API.Domain.Storefront.Services;

public class StorefrontService(GenericRepository<Models.Storefront, GameLibraryDbContext> repository) : IStorefrontService
{
    public Task<List<Models.Storefront>> ListAsync()
    {
        return repository.ListAsync();
    }

    public Task<bool> ExistsByUrlNameAsync(string urlName)
    {
        return repository.AnyAsync(lp => lp.UrlName == urlName);
    }
}