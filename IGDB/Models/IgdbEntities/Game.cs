// Auto-generated from IGDB proto file. Do not edit manually.
using System.Text.Json.Serialization;
using IGDB.Attributes;
using System.Collections.Generic;
using Common.JsonConverters;

namespace IGDB.Models.IgdbEntities;

[IgdbEndpoint("games")]
public sealed class Game : BaseIgdbEntity
{
    [JsonPropertyName("age_ratings")]
    public List<AgeRating>? AgeRatings { get; set; }

    [JsonPropertyName("aggregated_rating")]
    public double? AggregatedRating { get; set; }

    [JsonPropertyName("aggregated_rating_count")]
    public int? AggregatedRatingCount { get; set; }

    [JsonPropertyName("alternative_names")]
    public List<AlternativeName>? AlternativeNames { get; set; }

    [JsonPropertyName("artworks")]
    public List<Artwork>? Artworks { get; set; }

    [JsonPropertyName("bundles")]
    public List<Game>? Bundles { get; set; }

    [JsonPropertyName("cover")]
    public Cover? Cover { get; set; }

    [JsonPropertyName("dlcs")]
    public List<Game>? Dlcs { get; set; }

    [JsonPropertyName("expansions")]
    public List<Game>? Expansions { get; set; }

    [JsonPropertyName("external_games")]
    public List<ExternalGame>? ExternalGames { get; set; }

    [JsonPropertyName("first_release_date")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? FirstReleaseDate { get; set; }

    [JsonPropertyName("franchise")]
    public Franchise? Franchise { get; set; }

    [JsonPropertyName("franchises")]
    public List<Franchise>? Franchises { get; set; }

    [JsonPropertyName("game_engines")]
    public List<GameEngine>? GameEngines { get; set; }

    [JsonPropertyName("game_modes")]
    public List<GameMode>? GameModes { get; set; }

    [JsonPropertyName("genres")]
    public List<Genre>? Genres { get; set; }

    [JsonPropertyName("hypes")]
    public int? Hypes { get; set; }

    [JsonPropertyName("involved_companies")]
    public List<InvolvedCompany>? InvolvedCompanies { get; set; }

    [JsonPropertyName("keywords")]
    public List<Keyword>? Keywords { get; set; }

    [JsonPropertyName("multiplayer_modes")]
    public List<MultiplayerMode>? MultiplayerModes { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("parent_game")]
    public Game? ParentGame { get; set; }

    [JsonPropertyName("platforms")]
    public List<Platform>? Platforms { get; set; }

    [JsonPropertyName("player_perspectives")]
    public List<PlayerPerspective>? PlayerPerspectives { get; set; }

    [JsonPropertyName("rating")]
    public double? Rating { get; set; }

    [JsonPropertyName("rating_count")]
    public int? RatingCount { get; set; }

    [JsonPropertyName("release_dates")]
    public List<ReleaseDate>? ReleaseDates { get; set; }

    [JsonPropertyName("screenshots")]
    public List<Screenshot>? Screenshots { get; set; }

    [JsonPropertyName("similar_games")]
    public List<Game>? SimilarGames { get; set; }

    [JsonPropertyName("slug")]
    public string? Slug { get; set; }

    [JsonPropertyName("standalone_expansions")]
    public List<Game>? StandaloneExpansions { get; set; }

    [JsonPropertyName("storyline")]
    public string? Storyline { get; set; }

    [JsonPropertyName("summary")]
    public string? Summary { get; set; }

    [JsonPropertyName("tags")]
    public List<int>? Tags { get; set; }

    [JsonPropertyName("themes")]
    public List<Theme>? Themes { get; set; }

    [JsonPropertyName("total_rating")]
    public double? TotalRating { get; set; }

    [JsonPropertyName("total_rating_count")]
    public int? TotalRatingCount { get; set; }

    [JsonPropertyName("updated_at")]
    [JsonConverter(typeof(UnixTimestampConverter))]
    public DateTimeOffset? UpdatedAt { get; set; }

    [JsonPropertyName("url")]
    public string? Url { get; set; }

    [JsonPropertyName("version_parent")]
    public Game? VersionParent { get; set; }

    [JsonPropertyName("version_title")]
    public string? VersionTitle { get; set; }

    [JsonPropertyName("videos")]
    public List<GameVideo>? Videos { get; set; }

    [JsonPropertyName("websites")]
    public List<Website>? Websites { get; set; }

    [JsonPropertyName("remakes")]
    public List<Game>? Remakes { get; set; }

    [JsonPropertyName("remasters")]
    public List<Game>? Remasters { get; set; }

    [JsonPropertyName("expanded_games")]
    public List<Game>? ExpandedGames { get; set; }

    [JsonPropertyName("ports")]
    public List<Game>? Ports { get; set; }

    [JsonPropertyName("forks")]
    public List<Game>? Forks { get; set; }

    [JsonPropertyName("language_supports")]
    public List<LanguageSupport>? LanguageSupports { get; set; }

    [JsonPropertyName("game_localizations")]
    public List<GameLocalization>? GameLocalizations { get; set; }

    [JsonPropertyName("collections")]
    public List<Collection>? Collections { get; set; }

    [JsonPropertyName("game_status")]
    public GameStatus? GameStatus { get; set; }

    [JsonPropertyName("game_type")]
    public GameType? GameType { get; set; }
}