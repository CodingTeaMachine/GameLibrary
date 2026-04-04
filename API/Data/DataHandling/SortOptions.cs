namespace API.Data.DataHandling;

public record SortOptions
{
	public required string Field { get; init; }
	public SortDirection Direction { get; init; }
}