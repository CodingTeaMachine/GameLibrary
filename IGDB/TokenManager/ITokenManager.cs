using IGDB.Models.Auth;

namespace IGDB.TokenManager;

public interface ITokenManager
{
	public Task<string> GetTokenAsync();
	public void InvalidateToken(IgdbToken token);
	public Task SaveTokenAsync(LoginOutput loginOutput);
}