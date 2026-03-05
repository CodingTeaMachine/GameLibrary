using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.ApplicationUser.Services;


public class ApplicationUserService(GameLibraryDbContext dbContext) : IApplicationUserService
{
	public async Task<List<Storefront.Models.Storefront>> GetConnectedStorefronts(string userId)
	{
		var user = await dbContext.Users
			.Include(usr => usr.StorefrontConnections)
			.ThenInclude(lbl => lbl.Storefront)
			.FirstOrDefaultAsync(u => u.Id.Equals(userId));

		return user != null 
			? user.StorefrontConnections.Select(sfc => sfc.Storefront).ToList() 
			: [];
	}
}