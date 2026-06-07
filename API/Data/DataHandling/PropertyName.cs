using System.Linq.Expressions;

namespace API.Data.DataHandling;

public static class PropertyName
{
	public static string Of<T, TProp>(Expression<Func<T, TProp>> expr)
	{
		var parts = new Stack<string>();
		Expression? current = expr.Body;

		while (current is MemberExpression member)
		{
			parts.Push(member.Member.Name);
			current = member.Expression;
		}

		if (parts.Count == 0)
			throw new ArgumentException("Expression is not a member access.", nameof(expr));

		return string.Join(".", parts);
	}
}