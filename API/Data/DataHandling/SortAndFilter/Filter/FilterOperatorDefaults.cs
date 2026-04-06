namespace API.Data.DataHandling.SortAndFilter.Filter;

public static class FilterOperatorDefaults
{
	public static FilterOperator GetDefault(FilterFieldType type, FilterValue value)
	{
		if (value.IsArray)
		{
			return type switch
			{
				FilterFieldType.String => FilterOperator.ContainsInsensitive,
				FilterFieldType.Number => FilterOperator.Equal, // will translate to IN
				FilterFieldType.Date => FilterOperator.Equal,
				FilterFieldType.Boolean => FilterOperator.Equal,
				_ => throw new ArgumentOutOfRangeException(nameof(type))
			};
		}

		return type switch
		{
			FilterFieldType.String => FilterOperator.ContainsInsensitive,
			FilterFieldType.Number => FilterOperator.Equal,
			FilterFieldType.Date => FilterOperator.Equal,
			FilterFieldType.Boolean => FilterOperator.Equal,
			_ => throw new ArgumentOutOfRangeException(nameof(type))
		};
	}
}