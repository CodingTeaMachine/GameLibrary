namespace API.Data.DataHandling.SortAndFilter.Sort;

public record SortOptions
{
	public required string Field { get; init; }
	public SortDirection Direction { get; init; }
}