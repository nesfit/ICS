using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using Lecture05.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Lecture05.Tests;

public abstract class SqliteTest : IDisposable
{
    protected SqliteConnection Connection { get; } = new("Data Source=:memory:");
    protected ITestOutputHelper Output { get; }

    /// <summary>SQL commands sent to the database since the test started.</summary>
    protected List<string> Commands { get; } = [];

    protected SqliteTest(ITestOutputHelper output)
    {
        Output = output;
        Connection.Open();
        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureCreated();
        Commands.Clear();
    }

    protected CookBookDbContext CreateDbContext() => new(CreateOptions(new DbContextOptionsBuilder<CookBookDbContext>()));

    protected DbContextOptions CreateOptions(DbContextOptionsBuilder builder)
        => builder.UseSqlite(Connection)
            .LogTo(message => { Commands.Add(message); Output.WriteLine(message); }, [RelationalEventId.CommandExecuted])
            .Options;

    protected async Task<Recipe> SaveLemonadeAsync()
    {
        var lemon = Ingredient.Create("Lemon").Value;
        var lemonade = CreateRecipe("Lemonade", lemon);
        await using var dbContext = CreateDbContext();
        dbContext.AddRange(lemon, lemonade);
        await dbContext.SaveChangesAsync();
        Commands.Clear();
        return lemonade;
    }

    protected static Recipe CreateRecipe(string name, Ingredient ingredient)
        => Recipe.Create(
            RecipeName.CreateObject(name).Value,
            RecipeDuration.CreateObject(TimeSpan.FromMinutes(5)).Value,
            [new RecipeIngredientData(ingredient.Id, Amount(3), MeasurementUnit.Pieces)]).Value;

    protected static IngredientAmount Amount(decimal value) => IngredientAmount.CreateObject(value).Value;

    public void Dispose() => Connection.Dispose();
}
