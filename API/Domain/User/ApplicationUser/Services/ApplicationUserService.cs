using API.Data;
using API.Domain.Storefront.Models;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.ApplicationUser.Services;


public class ApplicationUserService(GenericRepository<Models.ApplicationUser> repository) : IApplicationUserService
{
	public async Task<List<Storefront.Models.Storefront>> GetConnectedStorefronts(string userId)
	{
		var user = await repository.FirstAsync(
			filter: u => u.Id.Equals(userId), 
			includes: u => u
				.Include(usr => usr.StorefrontConnections)
				.ThenInclude(lbl => lbl.Storefront));

		if (user == null)
		{
			return [];
		}
		
		return user.StorefrontConnections.Select(sfc => sfc.Storefront).ToList();
	}
}