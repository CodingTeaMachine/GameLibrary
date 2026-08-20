using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using API.Data.DataHandling.SortAndFilter;
using API.Data.DataHandling.SortAndFilter.Filter;
using API.Data.DataHandling.SortAndFilter.Sort;
using Microsoft.EntityFrameworkCore;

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
		AItemQueryOptions<T> options)
	{
		if (!options.SortableFields.TryGetValue(sort.Field, out var strategy))
			throw new ArgumentException($"Sorting on '{sort.Field}' is not allowed.");

		switch (strategy)
		{
			case SortStrategy.Default:
				return sort.Direction == SortDirection.Ascending
					? query.OrderBy(sort.Field)
					: query.OrderBy($"{sort.Field} descending");

			case SortStrategy.OrdinalCaseInsensitive:
			{
				var parameter = Expression.Parameter(typeof(T), "e");
				Expression body = parameter;
				foreach (var part in sort.Field.Split('.'))
					body = Expression.PropertyOrField(body, part);

				if (body.Type != typeof(string))
					throw new NotSupportedException(
						$"SortStrategy.OrdinalCaseInsensitive only supports string fields ('{sort.Field}').");

				var toLowerMethod = typeof(string).GetMethod(nameof(string.ToLower), Type.EmptyTypes)!;
				body = Expression.Call(body, toLowerMethod);

				var collateMethod = typeof(RelationalDbFunctionsExtensions)
					.GetMethod(nameof(RelationalDbFunctionsExtensions.Collate))!
					.MakeGenericMethod(typeof(string));

				body = Expression.Call(
					collateMethod,
					Expression.Property(null, typeof(EF), nameof(EF.Functions)),
					body,
					Expression.Constant("C"));

				var keySelector = Expression.Lambda<Func<T, string>>(body, parameter);

				return sort.Direction == SortDirection.Ascending
					? query.OrderBy(keySelector)
					: query.OrderByDescending(keySelector);
			}

			default:
				return query;
		}
	}

	public static IQueryable<T> If<T>(
		this IQueryable<T> query,
		bool condition,
		Func<IQueryable<T>, IQueryable<T>> transform)
		=> condition ? transform(query) : query;
}