using System.Text.Json;
using System.Text.Json.Serialization;

namespace Common.JsonConverters;

public class UnixTimestampConverter : JsonConverter<DateTimeOffset?>
{
	public override DateTimeOffset? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Null) return null;
        
		var unixTimestamp = reader.GetInt64();
		return DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset? value, JsonSerializerOptions options)
	{
		if (value is null) writer.WriteNullValue();
		else writer.WriteNumberValue(value.Value.ToUnixTimeSeconds());
	}
}