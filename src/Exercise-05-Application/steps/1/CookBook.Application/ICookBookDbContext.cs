using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application;

/// <summary>
/// What the application needs from the database: something to ask, and a way to save.
/// </summary>
public interface ICookBookDbContext
{
    DbSet<Ingredient> Ingredients { get; }
    DbSet<Recipe> Recipes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
