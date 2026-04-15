var builder = WebApplication.CreateBuilder(
    new WebApplicationOptions(){
        WebRootPath = "wwwroot"
        });
var app = builder.Build();

//Enabel wwwroot folder to serve static files
app.UseStaticFiles();

app.MapGet("/", () => "Hello World!");

app.Run();
