using IGDB.Client.Models.Auth;

namespace IGDB.Client.Services.Auth;

public interface IIgdbAuthService
{
	public Task<LoginOutput> LoginAsync(LoginInput input);
}