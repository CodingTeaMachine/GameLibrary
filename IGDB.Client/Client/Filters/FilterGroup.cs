namespace IGDB.Client.Client.Filters;

public class FilterGroup(IEnumerable<IFilterExpression> filters, LogicalOperator logicalOperator)
{
	public string Build()
	{
		var op = logicalOperator switch
		{
			LogicalOperator.And => '&',
			LogicalOperator.Or => '|',
			_ => throw new ArgumentOutOfRangeException("Invalid LogicalOperator: " + logicalOperator)
		};

		return string.Join($" {op} ", filters.Select(f => f.Build()));
	}
}