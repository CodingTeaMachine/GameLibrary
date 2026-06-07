namespace IGDB.Client.Fields.Game;

public class GameExternalGameSourceFields : IFieldDefinition
{
	public string[] Fields =>
	[
		"uid",
		"game.id",
		"external_game_source.id"
	];
}