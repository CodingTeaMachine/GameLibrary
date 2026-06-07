using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json.Serialization;
using Common.Extensions;
using IGDB.Client.Models;

namespace IGDB.Client.Helpers;

public static class ExpressionToJsonFieldConverter
{
	public static string Convert<T>(Expression<Func<T, object?>> field) where T : BaseIgdbEntity
	{
		var member = field.Body as MemberExpression ?? (field.Body as UnaryExpression)?.Operand as MemberExpression;

		if (member == null)
			throw new ArgumentException($"Expression '{field}' refers to a method, not a property."); // TODO: i18n

		var parts = new List<string>();
		MemberExpression? current = member;

		while (current is not null)
		{
			var property = current.Member.DeclaringType?.GetProperty(current.Member.Name);
			var attribute = property?.GetCustomAttribute<JsonPropertyNameAttribute>();

			parts.Add(attribute?.Name ?? current.Member.Name.ToSnakeCase());

			current = current.Expression as MemberExpression;
		}

		parts.Reverse();

		return string.Join(".", parts);
	}
}