using API.Domain.Storefront.Models;

namespace API.Domain.User.ApplicationUser.Services;

public interface IApplicationUserService
{
	Task<List<Storefront.Models.Storefront>> GetConnectedStorefronts(string userId);
}