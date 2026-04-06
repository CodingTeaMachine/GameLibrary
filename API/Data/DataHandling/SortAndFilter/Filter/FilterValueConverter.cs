using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.Data.DataHandling.SortAndFilter.Filter;

public class FilterValueConverter : JsonConverter<FilterValue>
{
	public override FilterValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.StartArray)
		{
			var values = new List<string>();
			while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
			{
				values.Add(ReadScalar(ref reader));
			}

			return new FilterValue([.. values]);
		}

		return new FilterValue([ReadScalar(ref reader)]);
	}

	private static string ReadScalar(ref Utf8JsonReader reader) => reader.TokenType switch
	{
		JsonTokenType.String => reader.GetString()!,
		JsonTokenType.Number => reader.GetInt64().ToString(),
		JsonTokenType.True => "true",
		JsonTokenType.False => "false",
		_ => throw new JsonException($"Unexpected token type: {reader.TokenType}")
	};

	public override void Write(Utf8JsonWriter writer, FilterValue value, JsonSerializerOptions options)
	{
		if (value.IsArray)
			JsonSerializer.Serialize(writer, value.Values, options);
		else
			writer.WriteStringValue(value.Single);
	}
}