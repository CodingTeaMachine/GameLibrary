using Backend.Domain.LibraryProviders;

namespace Backend.Domain.User.ApplicationUser;

public interface IApplicationUserService
{
	Task<List<LibraryProvider>> GetConnectedLibraryProviders(string userId);
}