using Backend.Domain.User.Session;

namespace Backend.Domain.User.Auth;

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