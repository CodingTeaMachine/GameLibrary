using System.Net;

namespace Backend.Exceptions.HttpError;

public class ApiException(
    string message,
    HttpStatusCode status = HttpStatusCode.BadRequest,
    ApiErrorType error = ApiErrorType.BadRequest,
    List<string>? details = null)
    : Exception(message)
{
    public HttpStatusCode Status { get; } = status;
    public ApiErrorType Error { get; } = error;
    public List<string> Details { get; } = details ?? [];
}