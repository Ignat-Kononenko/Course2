var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDefaultFiles(); // wwwroot: default.html, default.html, index.html
app.UseStaticFiles(); // после UseDefaultFiles

app.MapGet("/aspnetcore", () => "Hello aspnetcore!");   // никогда не выполнится
app.UseWelcomePage("/aspnetcore");


app.Run();
