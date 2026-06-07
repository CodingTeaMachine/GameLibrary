using System.Linq.Expressions;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client.Filters;

public class ScalarFilter<TEntity, TValue> : IFilterExpression where TEntity : BaseIgdbEntity
	where TValue : struct
{
	private readonly TValue _value;

	public ScalarFilter(string field, QueryType queryType, TValue value)
	{
		_value = value;
		Field = field;
		Operator = queryType;
	}

	public ScalarFilter(string field, QueryType queryType, Func<TValue> valueFactory)
	{
		_value = valueFactory();
		Field = field;
		Operator = queryType;
	}

	public ScalarFilter(Expression<Func<TEntity, object?>> field, QueryType queryType, TValue value)
	{
		_value = value;
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}

	public ScalarFilter(Expression<Func<TEntity, object?>> field, QueryType queryType, Func<TValue> valueFactory)
	{
		_value = valueFactory();
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}


	public string Field { get; }
	public QueryType Operator { get; }

	public string Build()
	{
		var opString = Operator switch
		{
			QueryType.Equal => "=",
			QueryType.NotEqual => "!=",
			QueryType.GreaterThan => ">",
			QueryType.GreaterThanOrEqual => ">=",
			QueryType.LessThan => "<",
			QueryType.LessThanOrEqual => "<=",
			_ => throw new InvalidOperationException($"Operator {Operator} is not valid for a scalar filter.")
		};

		return $"{Field} {opString} {_value}";
	}
}