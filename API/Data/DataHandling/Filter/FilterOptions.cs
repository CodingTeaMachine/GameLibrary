using System.Text.Json.Serialization;

namespace API.Data.DataHandling.Filter;

public record FilterOptions
{
	public required string Field { get; init; }
	public required FilterValue Value { get; init; }
}