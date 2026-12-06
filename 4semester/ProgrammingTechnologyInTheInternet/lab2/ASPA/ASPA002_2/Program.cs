using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var options = new DefaultFilesOptions();
options.DefaultFileNames.Clear();
options.DefaultFileNames.Add("Neumann.html");

app.UseDefaultFiles(options); // Настройка Middleware для поиска Neumann.html

app.UseStaticFiles();

app.UseStaticFiles(new StaticFileOptions
{
  FileProvider = new PhysicalFileProvider(
      Path.Combine(builder.Environment.ContentRootPath, "Picture")),
      RequestPath = "/static"
});

app.MapGet("/hw", () => "Hello World!");

app.Run();
