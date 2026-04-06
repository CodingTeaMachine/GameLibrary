namespace API.Data.DataHandling.SortAndFilter.Filter;

public enum FilterOperator
{
	Equal = 0,
	NotEqual = 1,
	GreaterThan = 2,
	GreaterThanOrEqual = 3,
	LessThan = 4,
	LessThanOrEqual = 5,
	StartsWithSensitive = 6,
	StartsWithInsensitive = 7,
	EndsWithSensitive = 8,
	EndsWithInsensitive = 9,
	ContainsSensitive = 11,
	ContainsInsensitive = 12,
	NotNull = 13,
	Null = 14,
}