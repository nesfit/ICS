using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

public class CookBookDbContext : DbContext
{
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=cookbook.db")
            .LogTo(Console.WriteLine, [RelationalEventId.CommandExecuted],
                options: DbContextLoggerOptions.None);
}

public class Recipe
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<RecipeIngredient> Ingredients { get; } = [];
}

public class RecipeIngredient
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int RecipeId { get; set; }
}
