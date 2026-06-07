namespace IGDB.Client.Client.Filters;

public enum QueryType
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
	MiddleSensitive = 10,
	MiddleInsensitive = 11,
	NotNull = 12,
	Null = 13,
	InAnd = 14,
	NotInAnd = 15,
	InOr = 16,
	NotInOr = 17,
	ExactList = 18,
}