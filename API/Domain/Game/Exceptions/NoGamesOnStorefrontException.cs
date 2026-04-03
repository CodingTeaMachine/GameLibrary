namespace API.Domain.Game.Exceptions;

/// <inheritdoc />
public class NoGamesOnStorefrontException(string storefrontName)
	: Exception($"No games found on storefront {storefrontName}") // TODO: i18n
{
}