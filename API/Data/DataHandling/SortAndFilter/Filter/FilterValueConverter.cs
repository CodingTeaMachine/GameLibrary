using System.Text.Json;
using System.Text.Json.Serialization;

namespace API.Data.DataHandling.SortAndFilter.Filter;

public class FilterValueConverter : JsonConverter<FilterValue>
{
	public override FilterValue? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.StartArray)
		{
			var values = JsonSerializer.Deserialize<string[]>(ref reader, options)!;
			return new FilterValue(values);
		}

		// scalar — wrap it in an array internally
		var value = reader.GetString()!;
		return new FilterValue([value]);
	}

	public override void Write(Utf8JsonWriter writer, FilterValue value, JsonSerializerOptions options)
	{
		if (value.IsArray)
			JsonSerializer.Serialize(writer, value.Values, options);
		else
			writer.WriteStringValue(value.Single);
	}
}