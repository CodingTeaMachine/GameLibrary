namespace API.Data.DataHandling.SortAndFilter.Filter;

public static class FilterOperatorMap
{
	public static readonly Dictionary<FilterFieldType, FilterOperator[]> Allowed =
		new()
		{
			[FilterFieldType.String] =
			[
				FilterOperator.Equal,
				FilterOperator.NotEqual,
				FilterOperator.StartsWithSensitive,
				FilterOperator.StartsWithInsensitive,
				FilterOperator.EndsWithSensitive,
				FilterOperator.EndsWithInsensitive,
				FilterOperator.ContainsSensitive,
				FilterOperator.ContainsInsensitive,
				FilterOperator.Null,
				FilterOperator.NotNull
			],

			[FilterFieldType.Number] =
			[
				FilterOperator.Equal,
				FilterOperator.NotEqual,
				FilterOperator.GreaterThan,
				FilterOperator.GreaterThanOrEqual,
				FilterOperator.LessThan,
				FilterOperator.LessThanOrEqual,
				FilterOperator.Null,
				FilterOperator.NotNull
			],

			[FilterFieldType.Date] =
			[
				FilterOperator.Equal,
				FilterOperator.NotEqual,
				FilterOperator.GreaterThan,
				FilterOperator.GreaterThanOrEqual,
				FilterOperator.LessThan,
				FilterOperator.LessThanOrEqual,
				FilterOperator.Null,
				FilterOperator.NotNull
			],

			[FilterFieldType.Boolean] =
			[
				FilterOperator.Equal,
				FilterOperator.NotEqual,
				FilterOperator.Null,
				FilterOperator.NotNull
			]
		};
}