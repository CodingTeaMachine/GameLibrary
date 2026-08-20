namespace IGDB.Client.Client.Filters;

internal sealed class ScalarFilter<TValue>(string field, ComparisonOperator @operator, TValue value)
	: IFilterExpression where TValue : struct
{
	public string Build() => @operator switch
	{
		ComparisonOperator.Equal => $"{field} = {value}",
		ComparisonOperator.NotEqual => $"{field} != {value}",
		ComparisonOperator.GreaterThan => $"{field} > {value}",
		ComparisonOperator.GreaterThanOrEqual => $"{field} >= {value}",
		ComparisonOperator.LessThan => $"{field} < {value}",
		ComparisonOperator.LessThanOrEqual => $"{field} <= {value}",
		_ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, null)
	};
}