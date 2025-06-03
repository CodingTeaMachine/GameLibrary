using System.Net;
using System.Text.Json.Serialization;

namespace Backend.Exceptions.HttpError;

[JsonConverter(typeof(ApiErrorJsonConverter))]
public class ApiError
{
    public HttpStatusCode Status { get; set; }
    public ApiErrorType Error { get; set; }
    public string Message { get; set; } = null!;
    public List<string>? Details { get; set; }
}