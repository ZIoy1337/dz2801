using WebApplication2.Services;

namespace WebApplication2.Middlewares;

public class NumberInterpreterMiddleware
{
    private readonly RequestDelegate _next;

    public NumberInterpreterMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Query.TryGetValue("number", out var value))
        {
            if (int.TryParse(value, out int number))
            {
                context.Response.ContentType = "text/plain; charset=utf-8";

                if (Math.Abs(number) > 100000)
                {
                    await context.Response.WriteAsync("Помилка: Число поза діапазоном (макс. 100 000)");
                }
                else
                {
                    string result = NumberTranslator.Translate(number);
                    await context.Response.WriteAsync(result);
                }
                return;
            }
        }
        await _next(context);
    }
}