namespace IGDB.Client.Client.Filters;

internal sealed class StringFilter(string field, StringOperator @operator, string value) : IFilterExpression
{
	public string Build() => @operator switch
	{
		StringOperator.Equal => $"{field} = \"{value}\"",
		StringOperator.NotEqual => $"{field} != \"{value}\"",
		StringOperator.StartsWithSensitive => $"{field} = \"{value}\"*",
		StringOperator.StartsWithInsensitive => $"{field} ~ \"{value}\"*",
		StringOperator.EndsWithSensitive => $"{field} = *\"{value}\"",
		StringOperator.EndsWithInsensitive => $"{field} ~ *\"{value}\"",
		StringOperator.MiddleSensitive => $"{field} = *\"{value}\"*",
		StringOperator.MiddleInsensitive => $"{field} ~ *\"{value}\"*",
		_ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, null)
	};
}