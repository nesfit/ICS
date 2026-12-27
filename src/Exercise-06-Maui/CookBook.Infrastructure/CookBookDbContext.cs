using CookBook.Application;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure;

public class CookBookDbContext(DbContextOptions<CookBookDbContext> options) : DbContext(options), ICookBookDbContext
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<Recipe> Recipes => Set<Recipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        => modelBuilder.ApplyConfigurationsFromAssembly(typeof(CookBookDbContext).Assembly);
}
