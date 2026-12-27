using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

#region database
var connection = builder.Configuration.GetConnectionString("Recipes");
builder.Services.AddDbContext<RecipesDbContext>(options => options.UseNpgsql(connection));
#endregion

var app = builder.Build();

using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<RecipesDbContext>().Database.EnsureCreated();

app.MapGet("/", (RecipesDbContext db) => db.Recipes.Select(recipe => recipe.Name).ToListAsync());

app.MapPost("/{name}", async (string name, RecipesDbContext db) =>
{
    db.Recipes.Add(new Recipe { Name = name });
    await db.SaveChangesAsync();
});

app.Run();

class Recipe
{
    public int Id { get; set; }
    public required string Name { get; set; }
}

class RecipesDbContext(DbContextOptions<RecipesDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
}
