namespace IGDB.Client.Client.Filters;

public enum ComparisonOperator
{
	Equal,
	NotEqual,
	GreaterThan,
	GreaterThanOrEqual,
	LessThan,
	LessThanOrEqual
}

public enum StringOperator
{
	Equal,
	NotEqual,
	StartsWithSensitive,
	StartsWithInsensitive,
	EndsWithSensitive,
	EndsWithInsensitive,
	MiddleSensitive,
	MiddleInsensitive
}

public enum ListOperator
{
	InAnd,
	NotInAnd,
	InOr,
	NotInOr,
	ExactList
}

public enum NullOperator
{
	Null,
	NotNull
}