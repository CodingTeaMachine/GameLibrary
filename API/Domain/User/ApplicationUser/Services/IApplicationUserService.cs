namespace API.Domain.User.ApplicationUser.Services;

public interface IApplicationUserService
{
	Task<List<LibraryProvider.Models.LibraryProvider>> GetConnectedLibraryProviders(string userId);
}