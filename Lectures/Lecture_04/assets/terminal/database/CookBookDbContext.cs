using Microsoft.EntityFrameworkCore;

public record Recipe(string Name, int Id = 0);

public class CookBookDbContext : DbContext
{
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=test.db");
}
