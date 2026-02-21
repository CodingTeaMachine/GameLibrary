namespace IGDB.Models.Auth;

public record LoginInput(
	string ClientId,
	string ClientSecret
	);