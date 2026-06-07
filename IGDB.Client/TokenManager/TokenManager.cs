using DotNetEnv;
using IGDB.Client.Database;
using IGDB.Client.Models.Auth;
using IGDB.Client.Services.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IGDB.Client.TokenManager;

public class TokenManager(IgdbDbContext dbContext, IIgdbAuthService authService, ILogger<TokenManager> logger)
	: ITokenManager
{
	public async Task<string> GetTokenAsync()
	{
		var activeToken = await dbContext.IgdbTokens.FirstOrDefaultAsync(t => t.ExpiresAt > DateTime.UtcNow);

		if (activeToken != null)
		{
			logger.LogDebug("IGDB.Client.TokenManager: Returning token from db");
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
		logger.LogDebug("IGDB.Client.TokenManager: Invalidating token. {Token}", token.Token);
		dbContext.IgdbTokens.Remove(token);
	}

	public async Task SaveTokenAsync(LoginOutput loginOutput)
	{
		var activeToken = await dbContext.IgdbTokens.FirstOrDefaultAsync(t => t.ExpiresAt > DateTime.UtcNow);

		if (activeToken != null)
		{
			logger.LogDebug("IGDB.Client.TokenManager: Invalidating old token.");
			InvalidateToken(activeToken);
		}

		var dataToSave = new IgdbToken
		{
			Token = loginOutput.AccessToken,
			ExpiresAt = DateTime.UtcNow.AddSeconds(loginOutput.ExpiresIn),
			TokenType = loginOutput.TokenType
		};

		logger.LogDebug("IGDB.Client.TokenManager: Saving new token. {Token}", dataToSave.Token);

		await dbContext.IgdbTokens.AddAsync(dataToSave);
		await dbContext.SaveChangesAsync();
	}
}