using DbCommon.Repositories;
using DotNetEnv;
using IGDB.Database;
using IGDB.Models.Auth;
using IGDB.Services.Auth;
using Microsoft.Extensions.Logging;

namespace IGDB.TokenManager;

public class TokenManager(GenericRepository<IgdbToken, IgdbDbContext> tokenRepository, IIgdbAuthService authService, ILogger<TokenManager> logger)
	: ITokenManager
{
	public async Task<string> GetTokenAsync()
	{
		var activeToken = await tokenRepository.FirstAsync(t => t.ExpiresAt > DateTime.UtcNow);

		if (activeToken != null)
		{
			logger.LogDebug("IGDB.TokenManager: Returning token from db");
			return activeToken.Token;
		}
		
		var loginData = new LoginInput(
			ClientId: Env.GetString("CLIENT_ID"),
			ClientSecret: Env.GetString("CLIENT_SECRET")
		);
			
		var loginResponse = await authService.LoginAsync(loginData);
		await SaveTokenAsync(loginResponse);
			
		return loginResponse.AccessToken;
	}

	public void InvalidateToken(IgdbToken token)
	{
		logger.LogDebug("IGDB.TokenManager: Invalidating token. {Token}", token.Token);
		tokenRepository.Delete(token);
	}

	public async Task SaveTokenAsync(LoginOutput loginOutput)
	{
		var activeToken = await tokenRepository.FirstAsync(t => t.ExpiresAt > DateTime.UtcNow);

		if (activeToken != null)
		{
			logger.LogDebug("IGDB.TokenManager: Invalidating old token.");
			InvalidateToken(activeToken);
		}
		
		var dataToSave = new IgdbToken
		{
			Token = loginOutput.AccessToken,
			ExpiresAt = DateTime.UtcNow.AddSeconds(loginOutput.ExpiresIn),
			TokenType = loginOutput.TokenType
		};
		
		logger.LogDebug("IGDB.TokenManager: Saving new token. {Token}", dataToSave.Token);

		await tokenRepository.InsertAsync(dataToSave);
		await tokenRepository.SaveChangesAsync();
	}
}