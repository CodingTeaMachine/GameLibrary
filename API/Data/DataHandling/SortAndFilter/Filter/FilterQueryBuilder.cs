using System.Linq.Dynamic.Core;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace API.Data.DataHandling.SortAndFilter.Filter;

public static class FilterQueryBuilder
{
	public static IQueryable<T> ApplyFilter<T>(
		IQueryable<T> query,
		string property,
		FilterValue value,
		FilterOperator op)
	{
		return op switch
		{
			// ✅ Equality (handles IN automatically)
			FilterOperator.Equal => value.IsArray
				? query.Where($"{property} in @0", value.Values)
				: query.Where($"{property} == @0", value.Single),
			FilterOperator.NotEqual => value.IsArray
				? query.Where($"!({property} in @0)", value.Values)
				: query.Where($"{property} != @0", value.Single),
			// ✅ Comparisons (single value only)
			FilterOperator.GreaterThan =>
				query.Where($"{property} > @0", value.Single),
			FilterOperator.GreaterThanOrEqual =>
				query.Where($"{property} >= @0", value.Single),
			FilterOperator.LessThan =>
				query.Where($"{property} < @0", value.Single),
			FilterOperator.LessThanOrEqual =>
				query.Where($"{property} <= @0", value.Single),
			// ✅ String operations (case-sensitive)
			FilterOperator.StartsWithSensitive =>
				query.Where($"{property}.StartsWith(@0)", value.Single),
			FilterOperator.EndsWithSensitive =>
				query.Where($"{property}.EndsWith(@0)", value.Single),
			FilterOperator.ContainsSensitive => value.IsArray
				? BuildOr(query, property, value.Values, "Contains")
				: query.Where($"{property}.Contains(@0)", value.Single),
			// ✅ String operations (case-insensitive → PostgreSQL ILIKE)
			FilterOperator.StartsWithInsensitive =>
				ApplyILike(query, property, value.Single + "%"),
			FilterOperator.EndsWithInsensitive =>
				ApplyILike(query, property, "%" + value.Single),
			FilterOperator.ContainsInsensitive => value.IsArray
				? BuildOrILike(query, property, value.Values, "%{0}%")
				: ApplyILike(query, property, $"%{value.Single}%"),
			// ✅ Null checks
			FilterOperator.Null =>
				query.Where($"{property} == null"),
			FilterOperator.NotNull =>
				query.Where($"{property} != null"),
			_ => throw new NotSupportedException($"Operator {op} not supported")
		};
	}

	// 🔥 Helper: Single ILIKE via expression tree (bypasses Dynamic LINQ limitation)
	private static IQueryable<T> ApplyILike<T>(
		IQueryable<T> query,
		string property,
		string pattern)
	{
		var param = Expression.Parameter(typeof(T), "x");
		var prop = GetPropertyExpression(param, property);
		var lambda = BuildILikeLambda<T>(param, prop, pattern);
		return query.Where(lambda);
	}

	// 🔥 Helper: OR chaining for ILIKE with multiple values
	private static IQueryable<T> BuildOrILike<T>(
		IQueryable<T> query,
		string property,
		IEnumerable<string> values,
		string patternFormat)
	{
		var param = Expression.Parameter(typeof(T), "x");
		var prop = GetPropertyExpression(param, property);

		var orExpr = values
			.Select(v => string.Format(patternFormat, v))
			.Select(pattern => BuildILikeCall(prop, pattern))
			.Aggregate(Expression.OrElse);

		return query.Where(Expression.Lambda<Func<T, bool>>(orExpr, param));
	}

	// 🔥 Builds: NpgsqlDbFunctionsExtensions.ILike(EF.Functions, prop, pattern)
	private static Expression BuildILikeCall(Expression prop, string pattern)
	{
		var functions = Expression.Property(
			null,
			typeof(EF).GetProperty(nameof(EF.Functions))!);

		var iLikeMethod = typeof(NpgsqlDbFunctionsExtensions)
			.GetMethod(
				nameof(NpgsqlDbFunctionsExtensions.ILike),
				new[] { typeof(DbFunctions), typeof(string), typeof(string) })!;

		return Expression.Call(
			null,
			iLikeMethod,
			functions,
			prop,
			Expression.Constant(pattern));
	}

	private static Expression<Func<T, bool>> BuildILikeLambda<T>(
		ParameterExpression param,
		Expression prop,
		string pattern)
	{
		var call = BuildILikeCall(prop, pattern);
		return Expression.Lambda<Func<T, bool>>(call, param);
	}

	// 🔥 Helper: OR chaining for Contains (case-sensitive)
	private static IQueryable<T> BuildOr<T>(
		IQueryable<T> query,
		string property,
		IEnumerable<string> values,
		string method)
	{
		var conditions = values
			.Select((_, i) => $"{property}.{method}(@{i})")
			.ToArray();
		var predicate = string.Join(" OR ", conditions);
		return query.Where(predicate, values.Cast<object>().ToArray());
	}

	private static Expression GetPropertyExpression(Expression param, string property)
	{
		return property
			.Split('.')
			.Aggregate(param, Expression.PropertyOrField);
	}
}