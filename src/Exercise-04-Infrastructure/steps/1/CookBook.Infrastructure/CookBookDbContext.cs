using CookBook.Domain.Ingredients;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure;

public class CookBookDbContext(DbContextOptions<CookBookDbContext> options) : DbContext(options)
{
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
}
