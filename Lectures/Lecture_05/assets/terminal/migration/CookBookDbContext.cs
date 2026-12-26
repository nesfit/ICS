using Microsoft.EntityFrameworkCore;

public class CookBookDbContext : DbContext
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
        => options.UseSqlite("Data Source=cookbook.db");
}
