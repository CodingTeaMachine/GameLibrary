namespace IGDB.Client.Fields.Game;

public class GameSyncFields : IFieldDefinition
{
	public string[] Fields =>
	[
		"uid",
		"game.name", "game.first_release_date", "game.slug", "game.storyline", "game.summary",
		"game.alternative_names.name",
		"game.game_type.id",
		"game.cover.image_id",
		"game.genres.id",
		"game.language_supports.language.id", "game.language_supports.language_support_type.id",
		"game.themes.id",
		"game.screenshots.image_id",
		"game.involved_companies.developer", "game.involved_companies.publisher", "game.involved_companies.supporting",
		"game.involved_companies.porting",
		"game.involved_companies.company.name", "game.involved_companies.company.slug",
		"game.involved_companies.company.websites.trusted", "game.involved_companies.company.websites.type.id",
		"game.involved_companies.company.websites.url",
		"game.franchise.name", "game.franchise.slug",
		"game.age_ratings.id", "game.age_ratings.synopsis",
		"game.age_ratings.organization.id",
		"game.age_ratings.rating_category.id",
		"game.age_ratings.rating_content_descriptions.id",
		"game.websites.id", "game.websites.url", "game.websites.trusted", "game.websites.type.id",
		"external_game_source.id"
	];
}