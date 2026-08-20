using System.Linq.Expressions;
using API.Data.DataHandling.SortAndFilter.Filter;
using API.Data.DataHandling.SortAndFilter.Sort;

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


	public abstract IReadOnlyDictionary<string, SortStrategy> SortableFields { get; }

	public abstract HashSet<string> FilterableFields { get; }

	public virtual FilterFieldType GetFieldType(string field)
	{
		Type currentType = typeof(TItem);

		foreach (var part in field.Split('.'))
		{
			var prop = currentType.GetProperty(part)
			           ?? throw new ArgumentException($"Cannot find field '{field}' on type '{currentType.Name}'");

			currentType = prop.PropertyType;
		}

		// Unwrap nullable types
		currentType = Nullable.GetUnderlyingType(currentType) ?? currentType;

		if (currentType == typeof(string))
			return FilterFieldType.String;

		if (currentType == typeof(int) ||
		    currentType == typeof(long) ||
		    currentType == typeof(decimal) ||
		    currentType == typeof(double) ||
		    currentType == typeof(float))
			return FilterFieldType.Number;

		if (currentType == typeof(DateTime) || currentType == typeof(DateTimeOffset))
			return FilterFieldType.Date;

		if (currentType == typeof(bool))
			return FilterFieldType.Boolean;

		throw new NotSupportedException(
			$"Cannot infer FilterFieldType for property '{field}' of type '{currentType.Name}'");
	}
}