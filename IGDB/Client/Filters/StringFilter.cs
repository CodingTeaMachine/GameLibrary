using System.Linq.Expressions;
using IGDB.Helpers;
using IGDB.Models;

namespace IGDB.Client.Filters;

public class StringFilter<TEntity> : IFilterExpression where TEntity : BaseIgdbEntity
{
	private readonly string _value;
	public string Field { get; }
	public QueryType Operator { get; }

	public StringFilter(string field, QueryType queryType, string value)
	{
		_value = value;
		Field = field;
		Operator = queryType;
	}
	
	public StringFilter(string field, QueryType queryType, Func<string> valueFactory)
	{
		_value = valueFactory();
		Field = field;
		Operator = queryType;
	}
	
		
	public StringFilter(Expression<Func<TEntity, object?>> field, QueryType queryType, string value)
	{
		_value = value;
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}
	
	public StringFilter(Expression<Func<TEntity, object?>> field, QueryType queryType, Func<string> valueFactory)
	{
		_value = valueFactory();
		Field = ExpressionToJsonFieldConverter.Convert(field);
		Operator = queryType;
	}
	

	public string Build()
	{

		return Operator switch
		{
			QueryType.Equal              => $"{Field} = \"{_value}\"",
			QueryType.NotEqual           => $"{Field} != \"{_value}\"",

			QueryType.StartsWithSensitive   => $"{Field} = \"{_value}\"*",
			QueryType.StartsWithInsensitive => $"{Field} ~ \"{_value}\"*",

			QueryType.EndsWithSensitive     => $"{Field} = *\"{_value}\"",
			QueryType.EndsWithInsensitive   => $"{Field} ~ *\"{_value}\"",

			QueryType.MiddleSensitive        => $"{Field} = *\"{_value}\"*",
			QueryType.MiddleInsensitive      => $"{Field} ~ *\"{_value}\"*",

			_ => throw new InvalidOperationException($"Operator {Operator} is not valid for a string filter.")
		};
	}
}