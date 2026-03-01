using API.Domain.Storefront.Providers.S_Steam.Models.SteamAPI;

namespace API.Domain.Storefront.Providers.S_Steam.Mappers;

public static class SteamGameIdToGameIdMapper
{
	/// <summary>
	///		Maps a steam game to a game in our database
	/// </summary>
	/// <param name="steamGame"></param>
	/// <param name="game"></param>
	/// <returns>SteamId -> GameId</returns>
	public static KeyValuePair<string, long> Map(SteamGameDto steamGame, Game.Models.Game game)
	{
		return new KeyValuePair<string, long>(steamGame.AppId.ToString(), game.Id);
	}
	
	/// <summary>
	///		Maps a list of steam games to a list of games in our database
	/// </summary>
	/// <param name="steamGames"></param>
	/// <param name="games"></param>
	/// <returns>SteamId(string for comaptibility) -> GameId</returns>
	public static Dictionary<string, long> MapMany(IEnumerable<SteamGameDto> steamGames, IEnumerable<Game.Models.Game> games)
	{
		var gameArray = games as Game.Models.Game[] ?? games.ToArray();

		return steamGames
			.Select(steamGame => Map(steamGame, gameArray.First(g => g.Name == steamGame.Name)))
			.ToDictionary(mapResult => mapResult.Key, mapResult => mapResult.Value);
	}
}