

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "donoteven shall rule the world soon");

app.Run();
