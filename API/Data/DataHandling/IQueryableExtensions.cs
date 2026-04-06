using System.Linq.Dynamic.Core;
using API.Data.DataHandling.SortAndFilter;
using API.Data.DataHandling.SortAndFilter.Filter;
using API.Data.DataHandling.SortAndFilter.Sort;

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
			// Validate that the field is allowed
			var property = options.FilterableFields.FirstOrDefault(p => p == filter.Field)
			               ?? throw new ArgumentException($"Filtering on '{filter.Field}' is not allowed.");

			// Resolve the field type (you need a method in options)
			var fieldType = options.GetFieldType(property);

			// Determine the effective operator
			var op = filter.Resolve(fieldType);

			filter.Validate(fieldType, op);

			// Delegate to the centralized FilterQueryBuilder
			query = FilterQueryBuilder.ApplyFilter(query, property, filter.Value, op);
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
			SortDirection.Ascending => query.OrderBy(property),
			SortDirection.Descending => query.OrderBy($"{property} descending"),
			_ => query
		};
	}

	public static IQueryable<T> If<T>(
		this IQueryable<T> query,
		bool condition,
		Func<IQueryable<T>, IQueryable<T>> transform)
		=> condition ? transform(query) : query;
}