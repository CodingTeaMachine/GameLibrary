using System.Linq.Dynamic.Core;
using API.Data.DataHandling.Filter;

namespace API.Data.DataHandling;

public static class IQueryableExtensions
{
	public static IQueryable<T> ApplyFilters<T>(
		this IQueryable<T> query,
		IEnumerable<FilterOptions> filters,
		AItemQueryOptions<T> options)
	{
		foreach (var filter in filters)
		{
			
			var property = options.FilterableFields.FirstOrDefault(p => p == filter.Field)
			               ?? throw new ArgumentException($"Filtering on '{filter.Field}' is not allowed.");
			
			switch (filter.Value.Values.Length)
			{
				case 0:
					continue;
				case 1:
					query = query.Where($"{property} == @0", filter.Value.Single);
					break;
				default:
					query = query.Where($"{property} in @0", filter.Value.Values);
					break;
			}
		}
		return query;
	}
	
	public static IQueryable<T> ApplySort<T>(
		this IQueryable<T> query,
		SortOptions sort,
		AItemQueryOptions<T> options
	)
	{
		var property = options.SortableFields.FirstOrDefault(p => p == sort.Field)
		               ?? throw new ArgumentException($"Sorting on '{sort.Field}' is not allowed.");
		
		return sort.Direction switch
		{
			SortDirection.Ascending  => query.OrderBy(property),
			SortDirection.Descending => query.OrderBy($"{property} descending"),
			_ => query
		};
	}
}