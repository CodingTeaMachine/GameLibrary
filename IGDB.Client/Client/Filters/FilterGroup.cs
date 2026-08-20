namespace IGDB.Client.Client.Filters;

public class FilterGroup(LogicalOperator @operator = LogicalOperator.And) : IFilterExpression
{
	private readonly List<IFilterExpression> _filters = [];

	public FilterGroup Add(IFilterExpression filter)
	{
		_filters.Add(filter);
		return this;
	}

	public string Build()
	{
		var op = @operator switch
		{
			LogicalOperator.And => '&',
			LogicalOperator.Or => '|',
			_ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, null)
		};
		var joined = string.Join($" {op} ", _filters.Select(f => f.Build()));
		return _filters.Count > 1 ? $"({joined})" : joined;
	}
}