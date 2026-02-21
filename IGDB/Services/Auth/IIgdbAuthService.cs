using IGDB.Models.Auth;

namespace IGDB.Services.Auth;

public interface IIgdbAuthService
{
	public Task<LoginOutput> LoginAsync(LoginInput input);
}