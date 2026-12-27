var app = WebApplication.Create(args);

app.MapGet("/", () => "Recipes");

app.Run();
