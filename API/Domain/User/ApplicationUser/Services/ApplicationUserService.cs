using API.Data;
using Microsoft.EntityFrameworkCore;

namespace API.Domain.User.ApplicationUser.Services;


public class ApplicationUserService(GenericRepository<Models.ApplicationUser> repository) : IApplicationUserService
{
	public async Task<List<LibraryProvider.Models.LibraryProvider>> GetConnectedLibraryProviders(string userId)
	{
		var user = await repository.FirstAsync(
			filter: u => u.Id.Equals(userId), 
			includes: u => u
				.Include(usr => usr.LibraryProviderConnections)
				.ThenInclude(lbl => lbl.LibraryProvider));

		if (user == null)
		{
			return [];
		}
		
		return user.LibraryProviderConnections.Select(lpl => lpl.LibraryProvider).ToList();
	}
}