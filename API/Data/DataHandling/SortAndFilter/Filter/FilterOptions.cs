namespace API.Data.DataHandling.SortAndFilter.Filter;

public record FilterOptions(
	string Field,
	FilterValue Value,
	FilterOperator? Operator = null
)
{
	public FilterOperator Resolve(FilterFieldType fieldType) =>
		Operator ?? FilterOperatorDefaults.GetDefault(fieldType, Value);

	public void Validate(FilterFieldType type, FilterOperator op)
	{
		if (!FilterOperatorMap.Allowed[type].Contains(op))
			throw new ArgumentException($"Operator {op} is not allowed for {type}");
	}
}