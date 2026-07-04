using System.ComponentModel;
using System.Globalization;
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
		// Resolve the real CLR type of the target property once. We use this to
		// convert incoming string filter values to match it, since Dynamic LINQ
		// needs exact type matches to resolve Contains/in via reflection.
		var propertyType = GetPropertyType<T>(property);

		return op switch
		{
			// ✅ Equality (handles IN automatically)
			FilterOperator.Equal => value.IsArray
				? query.Where($"{property} in @0", ConvertValues(value.Values, propertyType))
				: query.Where($"{property} == @0", ConvertValue(value.Single, propertyType)),
			FilterOperator.NotEqual => value.IsArray
				? query.Where($"!({property} in @0)", ConvertValues(value.Values, propertyType))
				: query.Where($"{property} != @0", ConvertValue(value.Single, propertyType)),
			// ✅ Comparisons (single value only)
			FilterOperator.GreaterThan =>
				query.Where($"{property} > @0", ConvertValue(value.Single, propertyType)),
			FilterOperator.GreaterThanOrEqual =>
				query.Where($"{property} >= @0", ConvertValue(value.Single, propertyType)),
			FilterOperator.LessThan =>
				query.Where($"{property} < @0", ConvertValue(value.Single, propertyType)),
			FilterOperator.LessThanOrEqual =>
				query.Where($"{property} <= @0", ConvertValue(value.Single, propertyType)),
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

	private static Type GetPropertyType<T>(string property)
	{
		var param = Expression.Parameter(typeof(T), "x");
		return GetPropertyExpression(param, property).Type;
	}

	private static object? ConvertValue(string? raw, Type targetType)
	{
		if (raw is null)
			return null;

		var underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;

		if (underlyingType == typeof(string))
			return raw;

		if (underlyingType.IsEnum)
			return Enum.Parse(underlyingType, raw, ignoreCase: true);

		var converter = TypeDescriptor.GetConverter(underlyingType);
		if (converter.CanConvertFrom(typeof(string)))
			return converter.ConvertFromInvariantString(raw);

		return Convert.ChangeType(raw, underlyingType, CultureInfo.InvariantCulture);
	}

	private static Array ConvertValues(IEnumerable<string> values, Type targetType)
	{
		var converted = values.Select(v => ConvertValue(v, targetType)).ToArray();
		var typedArray = Array.CreateInstance(targetType, converted.Length);

		for (var i = 0; i < converted.Length; i++)
			typedArray.SetValue(converted[i], i);

		return typedArray;
	}
}