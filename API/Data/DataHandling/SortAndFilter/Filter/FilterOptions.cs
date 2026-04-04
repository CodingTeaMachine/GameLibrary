namespace API.Data.DataHandling.SortAndFilter.Filter;

public record FilterOptions
{
	public required string Field { get; init; }
	public required FilterValue Value { get; init; }
}