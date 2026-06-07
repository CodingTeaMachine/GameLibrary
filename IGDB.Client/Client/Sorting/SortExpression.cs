namespace IGDB.Client.Client.Sorting;

public class SortExpression(string field, SortDirection direction) : ISortExpression
{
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