using System.Linq.Expressions;
using IGDB.Client.Helpers;
using IGDB.Client.Models;

namespace IGDB.Client.Client.Filters;

public class NullFilter<TEntity> : IFilterExpression where TEntity : BaseIgdbEntity
{
	public NullFilter(string field, QueryType queryType)
	{
		Field = field;
		Operator = queryType;
	}

	public NullFilter(Expression<Func<TEntity, object?>> field, QueryType queryType)
	{
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}


	public string Field { get; }

	public QueryType Operator { get; }

	public string Build() => Operator switch
	{
		QueryType.Null => $"{Field} = null",
		QueryType.NotNull => $"{Field} != null",

		_ => throw new InvalidOperationException($"Operator {Operator} is not valid for a null filter.")
	};
}