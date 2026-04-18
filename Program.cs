using WebApplication2.Extensions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Використовуємо наше розширення
app.UseNumberInterpreter();

// Повідомлення для головної сторінки, якщо число не введено
app.Run(async (context) =>
{
    context.Response.ContentType = "text/plain; charset=utf-8";
    await context.Response.WriteAsync("Будь ласка, введіть число в URL, наприклад: ?number=1337");
});

app.Run();