using API.Domain.User.Session;
using API.Domain.User.Session.Services;

namespace API.Domain.User.Auth.Middleware;

public class CheckRefreshTokenInvalidatedMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context, ISessionService sessionService)
    {
        var isTokenInvalidated =
            await sessionService.ValidateRefreshTokenAsync(context.Request.Headers["Authorization"].ToString()
                .Replace("Bearer ", ""));

        if (isTokenInvalidated)
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsync("Unauthorized");
            return;
        }

        await next(context);
    }
}