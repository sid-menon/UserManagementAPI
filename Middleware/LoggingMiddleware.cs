namespace UserManagementAPI.Middleware;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    public LoggingMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext ctx)
    {
        Console.WriteLine($"[Request] {ctx.Request.Method} {ctx.Request.Path}");
        await _next(ctx);
        Console.WriteLine($"[Response] {ctx.Response.StatusCode}");
    }
}

public static class LoggingMiddlewareExtensions
{
    public static IApplicationBuilder UseSimpleLogging(this IApplicationBuilder app)
        => app.UseMiddleware<LoggingMiddleware>();
}
