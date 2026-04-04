using System.Linq.Expressions;

namespace API.Data.DataHandling;

public static class PropertyName
{
	public static string Of<T, TProp>(Expression<Func<T, TProp>> expr) => ((MemberExpression)expr.Body).Member.Name;
}