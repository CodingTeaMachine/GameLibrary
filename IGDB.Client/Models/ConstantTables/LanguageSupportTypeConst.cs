using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class LanguageSupportTypeConst
{
	public static readonly LanguageSupportType Audio = new()
	{
		Id = 1,
		Name = "Audio"
	};

	public static readonly LanguageSupportType Subtitles = new()
	{
		Id = 2,
		Name = "Subtitles"
	};

	public static readonly LanguageSupportType Interface = new()
	{
		Id = 3,
		Name = "Interface"
	};

	public static readonly IReadOnlyCollection<LanguageSupportType> All =
	[
		Audio,
		Subtitles,
		Interface
	];
}