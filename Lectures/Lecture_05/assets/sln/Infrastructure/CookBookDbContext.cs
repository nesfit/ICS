using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Infrastructure;

#region context
public class CookBookDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(CookBookDbContext).Assembly);
}
#endregion
