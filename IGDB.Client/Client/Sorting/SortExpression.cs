using System.Linq.Expressions;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client.Sorting;

public class SortExpression(string field, SortDirection direction = SortDirection.Ascending)
	: ISortExpression
{
	public static SortExpression For<T>(Expression<Func<T, object?>> field,
		SortDirection direction = SortDirection.Ascending) where T : BaseIgdbEntity
	{
		return new SortExpression
		(
			field: ExpressionToJsonFieldConverter.Convert(field),
			direction: direction
		);
	}

	public string Field { get; } = field;
	public SortDirection Direction { get; } = direction;

	public string Build()
	{
		var dir = Direction switch
		{
			SortDirection.Ascending => "asc",
			SortDirection.Descending => "desc",
			_ => throw new ArgumentOutOfRangeException("Invalid SortDirection: " + Direction)
		};

		return $"{Field} {dir}";
	}
}