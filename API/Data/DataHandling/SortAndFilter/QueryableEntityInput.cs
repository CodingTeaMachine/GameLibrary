using API.Data.DataHandling.SortAndFilter.Filter;
using API.Data.DataHandling.SortAndFilter.Sort;

namespace API.Data.DataHandling.SortAndFilter;

public record QueryableEntityInput
{
	public SortOptions? Sort { get; init; }
	public List<FilterOptions> Filters { get; init; } = [];
}