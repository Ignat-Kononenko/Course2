using Microsoft.AspNetCore.Diagnostics;
using System.Security.Cryptography;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Logging.AddFilter("Microsoft.AspNetCore.Diagnostics", LogLevel.None); // фильтр сообщений

        var app = builder.Build();

        app.UseExceptionHandler("/error"); // path к обработчику Exception

        app.MapGet("/", () => "Start ");
        app.MapGet("/test1", () =>
        {
            throw new Exception("--Exeption Test--");  // пользовательское исключение
        });

        app.MapGet("/test2", () =>
        {
            int x = 0, y = 5, z = 0;    // деление на 0
            z = y / x;
            return "test2";
        });

        app.MapGet("/test3", () =>
        {
            int[] x = new int[3] { 1, 2, 3 }; // выход за предел массива
            int y = x[3];
            return "test3";
        });

        app.Map("/error", async (ILogger<Program> logger, HttpContext context) =>
        {
            IExceptionHandlerFeature? exobj = context.Features.Get<IExceptionHandlerFeature>(); // добираемся к Exception
            await context.Response.WriteAsync($"<h1>Ooops!</h1>");
            logger.LogError(exobj?.Error, "ExceptionHandler");
        });

        app.Run();
    }
}