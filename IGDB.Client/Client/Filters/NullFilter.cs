namespace IGDB.Client.Client.Filters;

internal sealed class NullFilter(string field, NullOperator @operator) : IFilterExpression
{
	public string Build() => @operator switch
	{
		NullOperator.Null => $"{field} = null",
		NullOperator.NotNull => $"{field} != null",
		_ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, null)
	};
}