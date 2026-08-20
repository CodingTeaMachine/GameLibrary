namespace IGDB.Client.Client.Filters;

internal sealed class ListFilter<TValue>(string field, ListOperator @operator, IEnumerable<TValue> values)
	: IFilterExpression
{
	public string Build()
	{
		var joined = typeof(TValue) == typeof(string)
			? string.Join(",", values.Select(v => $"\"{v}\""))
			: string.Join(",", values);

		return @operator switch
		{
			ListOperator.InAnd => $"{field} = [{joined}]",
			ListOperator.NotInAnd => $"{field} ![{joined}]",
			ListOperator.InOr => $"{field} = ({joined})",
			ListOperator.NotInOr => $"{field} !({joined})",
			ListOperator.ExactList => $"{field} = {{{joined}}}",
			_ => throw new ArgumentOutOfRangeException(nameof(@operator), @operator, null)
		};
	}
}