using System.Linq.Expressions;

namespace API.Data.DataHandling.SortAndFilter;

public abstract class AItemQueryOptions<TItem>
{
	protected static string F<T>(Expression<Func<TItem, T>> expr)
	{
		var parts = new List<string>();
		MemberExpression? member = expr.Body as MemberExpression;

		while (member != null)
		{
			parts.Insert(0, member.Member.Name);
			member = member.Expression as MemberExpression;
		}

		return string.Join(".", parts);
	}

	public abstract HashSet<string> SortableFields { get; }

	public abstract HashSet<string> FilterableFields { get; }
}