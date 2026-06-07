using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class ThemeConst
{
	public static readonly Theme Action = new()
	{
		Id = 1,
		Name = "Action"
	};

	public static readonly Theme Fantasy = new()
	{
		Id = 17,
		Name = "Fantasy"
	};

	public static readonly Theme ScienceFiction = new()
	{
		Id = 18,
		Name = "Science fiction"
	};

	public static readonly Theme Horror = new()
	{
		Id = 19,
		Name = "Horror"
	};

	public static readonly Theme Thriller = new()
	{
		Id = 20,
		Name = "Thriller"
	};

	public static readonly Theme Survival = new()
	{
		Id = 21,
		Name = "Survival"
	};

	public static readonly Theme Historical = new()
	{
		Id = 22,
		Name = "Historical"
	};

	public static readonly Theme Stealth = new()
	{
		Id = 23,
		Name = "Stealth"
	};

	public static readonly Theme Comedy = new()
	{
		Id = 27,
		Name = "Comedy"
	};

	public static readonly Theme Business = new()
	{
		Id = 28,
		Name = "Business"
	};

	public static readonly Theme Drama = new()
	{
		Id = 31,
		Name = "Drama"
	};

	public static readonly Theme NonFiction = new()
	{
		Id = 32,
		Name = "Non-fiction"
	};

	public static readonly Theme Sandbox = new()
	{
		Id = 33,
		Name = "Sandbox"
	};

	public static readonly Theme Educational = new()
	{
		Id = 34,
		Name = "Educational"
	};

	public static readonly Theme Kids = new()
	{
		Id = 35,
		Name = "Kids"
	};

	public static readonly Theme OpenWorld = new()
	{
		Id = 38,
		Name = "Open world"
	};

	public static readonly Theme Warfare = new()
	{
		Id = 39,
		Name = "Warfare"
	};

	public static readonly Theme Party = new()
	{
		Id = 40,
		Name = "Party"
	};

	public static readonly Theme FourX = new()
	{
		Id = 41,
		Name = "4X (explore, expand, exploit, and exterminate)"
	};

	public static readonly Theme Erotic = new()
	{
		Id = 42,
		Name = "Erotic"
	};

	public static readonly Theme Mystery = new()
	{
		Id = 43,
		Name = "Mystery"
	};

	public static readonly Theme Romance = new()
	{
		Id = 44,
		Name = "Romance"
	};

	public static readonly IReadOnlyCollection<Theme> All =
	[
		Action,
		Fantasy,
		ScienceFiction,
		Horror,
		Thriller,
		Survival,
		Historical,
		Stealth,
		Comedy,
		Business,
		Drama,
		NonFiction,
		Sandbox,
		Educational,
		Kids,
		OpenWorld,
		Warfare,
		Party,
		FourX,
		Erotic,
		Mystery,
		Romance
	];
}