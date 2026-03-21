using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.Storefront.Services;

public class StorefrontService(GameLibraryDbContext dbContext) : IStorefrontService
{
    public async Task<List<Models.Storefront>> ListAsync()
    {
        return await dbContext.Storefronts.ToListAsync();
    }

    public async Task<bool> ExistsByIdAsync(long id)
    {
        return await dbContext.Storefronts.AnyAsync(lp => lp.Id == id);
    }
}