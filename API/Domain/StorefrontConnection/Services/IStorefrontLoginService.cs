namespace API.Domain.StorefrontConnection.Services;

public interface IStorefrontLoginService
{
    public Task CreateAsync(Models.StorefrontConnection storefrontConnection);

}