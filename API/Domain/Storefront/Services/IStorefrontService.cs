namespace API.Domain.Storefront.Services;

public interface IStorefrontService
{
    public Task<List<Models.Storefront>> ListAsync();
    public Task<bool> ExistsByIdAsync(long id);
}