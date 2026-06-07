using IGDB.Client.Models.Auth;
using IGDB.Client.TokenManager;
using IGDB.Moc.Data;
using Microsoft.Extensions.Options;

namespace IGDB.Moc.TokenManager;

public class TokenManager(IOptions<MocAuthOptions> options) : ITokenManager
{
	private readonly MocAuthOptions _options = options.Value;

	public Task<string> GetTokenAsync()
	{
		return Task.FromResult(_options.SimulateExpired ? "MOC_IGDB_TOKEN_EXPIRED" : _options.AccessToken);
	}

	public void InvalidateToken(IgdbToken token)
	{
	}

	public Task SaveTokenAsync(LoginOutput loginOutput)
	{
		return Task.CompletedTask;
	}
}