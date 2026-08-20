using System.Linq.Expressions;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client.Filters;

public enum ListMatchMode
{
	Any, // field contains at least one of the values -> ( )
	All, // field contains all of the values -> [ ]
	Exact // field contains exactly these values -> { }
}

public static class Filter<TEntity> where TEntity : BaseIgdbEntity
{
	private static string Resolve(Expression<Func<TEntity, object?>> field)
		=> ExpressionToJsonFieldConverter.Convert(field);

	// ---------- Scalar (struct) comparisons ----------

	public static IFilterExpression Equal<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.Equal, value);

	public static IFilterExpression Equal<TValue>(Expression<Func<TEntity, object?>> field, Func<TValue> valueFactory)
		where TValue : struct
		=> Equal(field, valueFactory());

	public static IFilterExpression NotEqual<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.NotEqual, value);

	public static IFilterExpression NotEqual<TValue>(Expression<Func<TEntity, object?>> field,
		Func<TValue> valueFactory)
		where TValue : struct
		=> NotEqual(field, valueFactory());

	public static IFilterExpression GreaterThan<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.GreaterThan, value);

	public static IFilterExpression GreaterThan<TValue>(Expression<Func<TEntity, object?>> field,
		Func<TValue> valueFactory)
		where TValue : struct
		=> GreaterThan(field, valueFactory());

	public static IFilterExpression GreaterThanOrEqual<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.GreaterThanOrEqual, value);

	public static IFilterExpression GreaterThanOrEqual<TValue>(Expression<Func<TEntity, object?>> field,
		Func<TValue> valueFactory)
		where TValue : struct
		=> GreaterThanOrEqual(field, valueFactory());

	public static IFilterExpression LessThan<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.LessThan, value);

	public static IFilterExpression LessThan<TValue>(Expression<Func<TEntity, object?>> field,
		Func<TValue> valueFactory)
		where TValue : struct
		=> LessThan(field, valueFactory());

	public static IFilterExpression LessThanOrEqual<TValue>(Expression<Func<TEntity, object?>> field, TValue value)
		where TValue : struct
		=> new ScalarFilter<TValue>(Resolve(field), ComparisonOperator.LessThanOrEqual, value);

	public static IFilterExpression LessThanOrEqual<TValue>(Expression<Func<TEntity, object?>> field,
		Func<TValue> valueFactory)
		where TValue : struct
		=> LessThanOrEqual(field, valueFactory());

	// ---------- String ----------

	public static IFilterExpression Equal(Expression<Func<TEntity, object?>> field, string value)
		=> new StringFilter(Resolve(field), StringOperator.Equal, value);

	public static IFilterExpression Equal(Expression<Func<TEntity, object?>> field, Func<string> valueFactory)
		=> Equal(field, valueFactory());

	public static IFilterExpression NotEqual(Expression<Func<TEntity, object?>> field, string value)
		=> new StringFilter(Resolve(field), StringOperator.NotEqual, value);

	public static IFilterExpression NotEqual(Expression<Func<TEntity, object?>> field, Func<string> valueFactory)
		=> NotEqual(field, valueFactory());

	public static IFilterExpression StartsWith(Expression<Func<TEntity, object?>> field, string value,
		bool caseSensitive = true)
		=> new StringFilter(
			Resolve(field),
			caseSensitive ? StringOperator.StartsWithSensitive : StringOperator.StartsWithInsensitive,
			value);

	public static IFilterExpression EndsWith(Expression<Func<TEntity, object?>> field, string value,
		bool caseSensitive = true)
		=> new StringFilter(
			Resolve(field),
			caseSensitive ? StringOperator.EndsWithSensitive : StringOperator.EndsWithInsensitive,
			value);

	public static IFilterExpression Contains(Expression<Func<TEntity, object?>> field, string value,
		bool caseSensitive = true)
		=> new StringFilter(
			Resolve(field),
			caseSensitive ? StringOperator.MiddleSensitive : StringOperator.MiddleInsensitive,
			value);

	// ---------- List ----------

	public static IFilterExpression In<TValue>(
		Expression<Func<TEntity, object?>> field,
		IEnumerable<TValue> values,
		ListMatchMode mode = ListMatchMode.Any)
		=> new ListFilter<TValue>(Resolve(field), ToInOperator(mode), values);

	public static IFilterExpression In<TValue>(
		string field,
		IEnumerable<TValue> values,
		ListMatchMode mode = ListMatchMode.Any)
		=> new ListFilter<TValue>(field, ToInOperator(mode), values);


	public static IFilterExpression In<TValue>(
		Expression<Func<TEntity, object?>> field,
		Func<IEnumerable<TValue>> valuesFactory,
		ListMatchMode mode = ListMatchMode.Any)
		=> In(field, valuesFactory(), mode);

	public static IFilterExpression NotIn<TValue>(
		Expression<Func<TEntity, object?>> field,
		IEnumerable<TValue> values,
		ListMatchMode mode = ListMatchMode.Any)
		=> new ListFilter<TValue>(Resolve(field), ToNotInOperator(mode), values);

	public static IFilterExpression NotIn<TValue>(
		Expression<Func<TEntity, object?>> field,
		Func<IEnumerable<TValue>> valuesFactory,
		ListMatchMode mode = ListMatchMode.Any)
		=> NotIn(field, valuesFactory(), mode);

	private static ListOperator ToInOperator(ListMatchMode mode) => mode switch
	{
		ListMatchMode.Any => ListOperator.InOr,
		ListMatchMode.All => ListOperator.InAnd,
		ListMatchMode.Exact => ListOperator.ExactList,
		_ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
	};

	private static ListOperator ToNotInOperator(ListMatchMode mode) => mode switch
	{
		ListMatchMode.Any => ListOperator.NotInOr,
		ListMatchMode.All => ListOperator.NotInAnd,
		ListMatchMode.Exact => throw new NotSupportedException("There is no negated form of an exact-list match."),
		_ => throw new ArgumentOutOfRangeException(nameof(mode), mode, null)
	};

	// ---------- Null ----------

	public static IFilterExpression Null(Expression<Func<TEntity, object?>> field)
		=> new NullFilter(Resolve(field), NullOperator.Null);

	public static IFilterExpression NotNull(Expression<Func<TEntity, object?>> field)
		=> new NullFilter(Resolve(field), NullOperator.NotNull);
}