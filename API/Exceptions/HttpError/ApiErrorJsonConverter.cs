using System.Text.Json;
using System.Text.Json.Serialization;

namespace Backend.Exceptions.HttpError;

public class ApiErrorJsonConverter : JsonConverter<ApiError>
{
    public override ApiError Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        // Since we're primarily concerned with writing, we can provide a basic implementation
        // or throw an exception if deserialization isn't needed
        throw new NotImplementedException("Deserialization of ApiError is not supported.");
    }

    public override void Write(Utf8JsonWriter writer, ApiError value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();

        // Write Status property (as number)
        writer.WriteNumber("status", (int)value.Status);

        // Write Error property (as string)
        writer.WriteString("error", value.Error.ToString());

        // Write Message property
        writer.WriteString("message", value.Message);

        // Write Details property if not null
        if (value.Details != null)
        {
            writer.WritePropertyName("details");
            JsonSerializer.Serialize(writer, value.Details, options);
        }

        writer.WriteEndObject();
    }
}