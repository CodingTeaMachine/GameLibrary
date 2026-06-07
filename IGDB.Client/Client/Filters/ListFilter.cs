using System.Linq.Expressions;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client.Filters;

public class ListFilter<TEntity, TValue> : IFilterExpression where TEntity : BaseIgdbEntity
{
	private readonly IEnumerable<TValue> _values;

	public ListFilter(string field, QueryType queryType, IEnumerable<TValue> values)
	{
		_values = values;
		Field = field;
		Operator = queryType;
	}

	public ListFilter(Expression<Func<TEntity, object?>> field, QueryType queryType,
		Func<IEnumerable<TValue>> valueFactory)
	{
		_values = valueFactory();
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}

	public ListFilter(Expression<Func<TEntity, object?>> field, QueryType queryType, IEnumerable<TValue> values)
	{
		_values = values;
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}

	public ListFilter(string field, QueryType queryType, Func<IEnumerable<TValue>> valueFactory)
	{
		_values = valueFactory();
		Field = field;
		Operator = queryType;
	}

	public string Field { get; }

	public QueryType Operator { get; }

	public string Build()
	{
		var joined = string.Join(",", _values);

		return Operator switch
		{
			QueryType.InAnd => $"{Field} = [{joined}]",
			QueryType.NotInAnd => $"{Field} != [{joined}]",

			QueryType.InOr => $"{Field} = ({joined})",
			QueryType.NotInOr => $"{Field} != ({joined})",

			QueryType.ExactList => $"{Field} = {{{joined}}}",

			_ => throw new InvalidOperationException($"Operator {Operator} is not valid for a list filter.")
		};
	}
}