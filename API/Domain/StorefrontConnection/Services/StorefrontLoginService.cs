using API.Data;

namespace API.Domain.StorefrontConnection.Services;

public class StorefrontLoginService(
    GameLibraryDbContext context, 
    GenericRepository<Models.StorefrontConnection> repository, 
    ILogger<StorefrontLoginService> logger
    )
    : IStorefrontLoginService
{
    public async Task CreateAsync(Models.StorefrontConnection storefrontConnection)
    {
        logger.LogInformation("Saving library provider login for user: {UserId}", storefrontConnection.UserId);
        var result = await repository.InsertAsync(storefrontConnection);
        await context.SaveChangesAsync();
        logger.LogInformation("Saved library provider login for user: {UserId} with id: {CreatedProviderLogin}", storefrontConnection.UserId, result.Entity.Id);
    }
}