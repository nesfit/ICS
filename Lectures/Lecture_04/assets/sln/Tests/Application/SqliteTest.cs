using Examples.Domain;
using Examples.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Lecture04.Tests.Application;

#region sqlite
public abstract class SqliteTest : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    protected SqliteTest()
    {
        _connection.Open();
        CreateDbContext().Database.EnsureCreated();
    }

    protected CookBookDbContext CreateDbContext()
        => new(new DbContextOptionsBuilder<CookBookDbContext>()
            .UseSqlite(_connection).Options);
    public void Dispose() => _connection.Dispose();
    #endregion

    /// <summary>Saves a recipe and the ingredient it needs.</summary>
    protected async Task<Recipe> SaveRecipeAsync()
    {
        var lemon = new Ingredient("Lemon");
        var recipe = TestData.CreateRecipe(lemon);
        await using var dbContext = CreateDbContext();
        dbContext.AddRange(lemon, recipe);
        await dbContext.SaveChangesAsync();
        return recipe;
    }
}
