using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Options;

namespace Backend.Exceptions.HttpError;

public class ExceptionHandlingMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        try
        {
            await next(context); // Continue pipeline
        }
        catch (Exception ex)
        {
            //TODO: Logging

            ApiError error;
            
            if (ex is ApiException apiException)
            {
                error = new ApiError
                {
                    Status = apiException.Status,
                    Error = apiException.Error,
                    Message = apiException.Message,
                    Details = apiException.Details,
                };
            }
            else
            {
                error = new ApiError
                {
                    Status = HttpStatusCode.InternalServerError,
                    Error = ApiErrorType.InternalServerError,
                    Message = ex.Message
                };
            }
            
            context.Response.StatusCode = (int) error.Status;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(error);
          
        }
    }
        
}