using Backend.Data;
using Backend.Domain.LibraryProviders;
using Microsoft.EntityFrameworkCore;

namespace Backend.Domain.User.ApplicationUser;


public class ApplicationUserService(GenericRepository<ApplicationUser> repository) : IApplicationUserService
{
	public async Task<List<LibraryProvider>> GetConnectedLibraryProviders(string userId)
	{
		var user = await repository.FirstAsync(
			filter: u => u.Id.Equals(userId), 
			includes: u => u
				.Include(usr => usr.LibraryProviderLogins)
				.ThenInclude(lbl => lbl.LibraryProvider));

		if (user == null)
		{
			return [];
		}
		
		return user.LibraryProviderLogins.Select(lpl => lpl.LibraryProvider).ToList();
	}
}