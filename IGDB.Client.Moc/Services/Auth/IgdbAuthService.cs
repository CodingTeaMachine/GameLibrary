using IGDB.Client.Models.Auth;
using IGDB.Client.Services.Auth;
using IGDB.Moc.Data;
using Microsoft.Extensions.Options;

namespace IGDB.Moc.Services.Auth;

public class IgdbAuthService(IOptions<MocAuthOptions> options) : IIgdbAuthService
{
	private readonly MocAuthOptions _options = options.Value;

	public Task<LoginOutput> LoginAsync(LoginInput input)
	{
		var result = new LoginOutput
		{
			AccessToken = _options.SimulateExpired ? "MOC_IGDB_TOKEN_EXPIRED" : _options.AccessToken,
			ExpiresIn = _options.SimulateExpired ? 0 : _options.ExpiresIn,
			TokenType = "Bearer"
		};

		return Task.FromResult(result);
	}
}