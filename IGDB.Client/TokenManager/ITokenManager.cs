using IGDB.Client.Models.Auth;

namespace IGDB.Client.TokenManager;

public interface ITokenManager
{
	public Task<string> GetTokenAsync();
	public void InvalidateToken(IgdbToken token);
	public Task SaveTokenAsync(LoginOutput loginOutput);
}