using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class GameTypeConst
{
	public static readonly GameType MainGame = new()
	{
		Id = 0,
		Type = "Main Game"
	};

	public static readonly GameType Dlc = new()
	{
		Id = 1,
		Type = "DLC"
	};

	public static readonly GameType Expansion = new()
	{
		Id = 2,
		Type = "Expansion"
	};

	public static readonly GameType Bundle = new()
	{
		Id = 3,
		Type = "Bundle"
	};

	public static readonly GameType StandaloneExpansion = new()
	{
		Id = 4,
		Type = "Standalone Expansion"
	};

	public static readonly GameType Mod = new()
	{
		Id = 5,
		Type = "Mod"
	};

	public static readonly GameType Episode = new()
	{
		Id = 6,
		Type = "Episode"
	};

	public static readonly GameType Season = new()
	{
		Id = 7,
		Type = "Season"
	};

	public static readonly GameType Remake = new()
	{
		Id = 8,
		Type = "Remake"
	};

	public static readonly GameType Remaster = new()
	{
		Id = 9,
		Type = "Remaster"
	};

	public static readonly IReadOnlyCollection<GameType> All =
	[
		MainGame,
		Dlc,
		Expansion,
		Bundle,
		StandaloneExpansion,
		Mod,
		Episode,
		Season,
		Remake,
		Remaster
	];
}