using DAL003;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

/*app.MapGet("/", () => "Hello World!");



app.Run();*/



Repository.JSONFileName = "Celebrities.json";
using(IRepository repository = Repository.Create("D:\\labs\\4semestr\\ProgrammingTechnologyInTheInternet\\labs\\lab3\\ASPA\\Celebrities"))
{
    DefaultFilesOptions options = new DefaultFilesOptions();
    options.DefaultFileNames.Clear();

    app.UseStaticFiles(); // после UseDefaultFiles
    //http- ответ
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Photo")),
        RequestPath = "/Celebrities/download",
        OnPrepareResponse = ctx =>
        {
            // Устанавливаем заголовки для скачивания
            ctx.Context.Response.Headers["Content-Disposition"] =
                $"attachment; filename={ctx.File.Name}";
        }
    });

    app.UseDirectoryBrowser(new DirectoryBrowserOptions()
    {
        FileProvider = new PhysicalFileProvider(
       Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Photo")),
        RequestPath = "/Celebrities/download",
        
    });
    
    app.MapGet("/Celebrities", () => repository.getAllCelebrities());  
    app.MapGet("/Celebrities/{id:int}",(int id) => repository.getCelebrityById(id));
    app.MapGet("/Celebrities/BySurname/{surname}", (string surname) => repository.getCelebritiesBySurname(surname));
    app.MapGet("/Celebrities/PhotoPathById/{id:int}", (int id) => repository.getPhotoPathById(id));
    app.MapGet("/", () => "Hello World!");
    app.Run();
}


