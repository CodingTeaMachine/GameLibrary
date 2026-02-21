using API.Data;
using API.Domain.Storefront.Models;
using DbCommon.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.ApplicationUser.Services;


public class ApplicationUserService(GenericRepository<Models.ApplicationUser, GameLibraryDbContext> repository) : IApplicationUserService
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