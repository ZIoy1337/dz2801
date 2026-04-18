using WebApplication2.Middlewares;

namespace WebApplication2.Extensions;

public static class MiddlewareExtensions
{
    public static IApplicationBuilder UseNumberInterpreter(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<NumberInterpreterMiddleware>();
    }
}