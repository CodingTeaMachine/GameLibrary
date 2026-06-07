using IGDB.Client.Models.IgdbEntities;

namespace IGDB.Client.Models.ConstantTables;

public static class AgeRatingContentDescriptionTypeConst
{
	public static readonly AgeRatingContentDescriptionType Content = new()
	{
		Id = 1,
		Name = "Content"
	};

	public static readonly AgeRatingContentDescriptionType InteractiveElement = new()
	{
		Id = 2,
		Name = "Interactive Element"
	};

	public static readonly IReadOnlyCollection<AgeRatingContentDescriptionType> All =
	[
		Content,
		InteractiveElement
	];
}