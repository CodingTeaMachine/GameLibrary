namespace IGDB.Client.Models.Auth;

public record LoginInput(
	string ClientId,
	string ClientSecret
);