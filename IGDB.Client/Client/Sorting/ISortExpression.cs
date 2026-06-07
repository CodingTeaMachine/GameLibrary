namespace IGDB.Client.Client.Sorting;

public interface ISortExpression
{
	public string Field { get; }
	public SortDirection Direction { get; }

	public string Build();
}