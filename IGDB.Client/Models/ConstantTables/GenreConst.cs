using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class GenreConst
{
	public static readonly Genre PointAndClick = new()
	{
		Id = 2,
		Name = "Point-and-click",
		Slug = "point-and-click"
	};

	public static readonly Genre Fighting = new()
	{
		Id = 4,
		Name = "Fighting",
		Slug = "fighting"
	};

	public static readonly Genre Shooter = new()
	{
		Id = 5,
		Name = "Shooter",
		Slug = "shooter"
	};

	public static readonly Genre Music = new()
	{
		Id = 7,
		Name = "Music",
		Slug = "music"
	};

	public static readonly Genre Platform = new()
	{
		Id = 8,
		Name = "Platform",
		Slug = "platform"
	};

	public static readonly Genre Puzzle = new()
	{
		Id = 9,
		Name = "Puzzle",
		Slug = "puzzle"
	};

	public static readonly Genre Racing = new()
	{
		Id = 10,
		Name = "Racing",
		Slug = "racing"
	};

	public static readonly Genre RealTimeStrategy = new()
	{
		Id = 11,
		Name = "Real Time Strategy (RTS)",
		Slug = "real-time-strategy-rts"
	};

	public static readonly Genre RolePlayingRpg = new()
	{
		Id = 12,
		Name = "Role-playing (RPG)",
		Slug = "role-playing-rpg"
	};

	public static readonly Genre Simulator = new()
	{
		Id = 13,
		Name = "Simulator",
		Slug = "simulator"
	};

	public static readonly Genre Sport = new()
	{
		Id = 14,
		Name = "Sport",
		Slug = "sport"
	};

	public static readonly Genre Strategy = new()
	{
		Id = 15,
		Name = "Strategy",
		Slug = "strategy"
	};

	public static readonly Genre TurnBasedStrategy = new()
	{
		Id = 16,
		Name = "Turn-based strategy (TBS)",
		Slug = "turn-based-strategy-tbs"
	};

	public static readonly Genre Tactical = new()
	{
		Id = 24,
		Name = "Tactical",
		Slug = "tactical"
	};

	public static readonly Genre HackAndSlash = new()
	{
		Id = 25,
		Name = "Hack and slash/Beat 'em up",
		Slug = "hack-and-slash-beat-em-up"
	};

	public static readonly Genre QuizTrivia = new()
	{
		Id = 26,
		Name = "Quiz/Trivia",
		Slug = "quiz-trivia"
	};

	public static readonly Genre Pinball = new()
	{
		Id = 30,
		Name = "Pinball",
		Slug = "pinball"
	};

	public static readonly Genre Adventure = new()
	{
		Id = 31,
		Name = "Adventure",
		Slug = "adventure"
	};

	public static readonly Genre Indie = new()
	{
		Id = 32,
		Name = "Indie",
		Slug = "indie"
	};

	public static readonly Genre Arcade = new()
	{
		Id = 33,
		Name = "Arcade",
		Slug = "arcade"
	};

	public static readonly Genre VisualNovel = new()
	{
		Id = 34,
		Name = "Visual Novel",
		Slug = "visual-novel"
	};

	public static readonly Genre CardAndBoardGame = new()
	{
		Id = 35,
		Name = "Card & Board Game",
		Slug = "card-and-board-game"
	};

	public static readonly Genre Moba = new()
	{
		Id = 36,
		Name = "MOBA",
		Slug = "moba"
	};

	public static readonly IReadOnlyCollection<Genre> All =
	[
		PointAndClick,
		Fighting,
		Shooter,
		Music,
		Platform,
		Puzzle,
		Racing,
		RealTimeStrategy,
		RolePlayingRpg,
		Simulator,
		Sport,
		Strategy,
		TurnBasedStrategy,
		Tactical,
		HackAndSlash,
		QuizTrivia,
		Pinball,
		Adventure,
		Indie,
		Arcade,
		VisualNovel,
		CardAndBoardGame,
		Moba,
	];
}