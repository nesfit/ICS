using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using Lecture05.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Tests;

public class LoadingTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task WithoutInclude_ListIsEmpty()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region no-include
        // Lemonade was saved with one ingredient
        var recipe = await dbContext.Recipes.SingleAsync(recipe => recipe.Id == id);

        Console.WriteLine(recipe.Ingredients.Count);
        #endregion
        Assert.Empty(recipe.Ingredients);
    }

    [Fact]
    public async Task WithInclude_ListIsLoaded()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region include
        var recipe = await dbContext.Recipes
            .Include(recipe => recipe.Ingredients)
            .SingleAsync(recipe => recipe.Id == id);
        #endregion
        Assert.Single(recipe.Ingredients);
        Assert.Contains("LEFT JOIN", Assert.Single(Commands));
    }

    [Fact]
    public async Task TwoQueries_ReturnSameObject()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region same-object
        var first = await dbContext.Recipes.SingleAsync(recipe => recipe.Id == id);
        var second = await dbContext.Recipes.SingleAsync(recipe => recipe.Id == id);

        Console.WriteLine(ReferenceEquals(first, second));
        #endregion
        Assert.Same(first, second);
        Assert.Equal(2, Commands.Count);
    }

    [Fact]
    public async Task NewEntryWithOwnId_IsNotSaved()
    {
        var id = (await SaveLemonadeAsync()).Id;
        var sugar = Ingredient.Create("Sugar").Value;
        await using var dbContext = new ContextWithoutValueGeneratedNever(CreateOptions(new DbContextOptionsBuilder<ContextWithoutValueGeneratedNever>()));
        async Task ActAsync()
        {
            #region new-entry
            var recipe = await dbContext.Recipes
                .Include(recipe => recipe.Ingredients)
                .SingleAsync(recipe => recipe.Id == id);

            dbContext.Ingredients.Add(sugar);
            recipe.AddIngredient(sugar.Id, Amount(20), MeasurementUnit.G);
            await dbContext.SaveChangesAsync();
            #endregion
        }

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(ActAsync);
        Assert.Contains(Commands, command => command.Contains("UPDATE \"RecipeIngredient\""));
    }

    [Fact]
    public async Task ValueObject_CanNotBeOpenedInQuery()
    {
        await SaveLemonadeAsync();
        await using var dbContext = CreateDbContext();
        async Task ActAsync()
        {
            #region name-value
            var recipes = await dbContext.Recipes
                .Where(recipe => recipe.Name.Value.Contains("mon"))
                .ToListAsync();
            #endregion
        }

        await Assert.ThrowsAsync<InvalidOperationException>(ActAsync);
    }

    [Fact]
    public async Task SqlOfQuery_CanBeShown()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region to-query-string
        var query = dbContext.Recipes.Where(recipe => recipe.Id == id);
        Console.WriteLine(query.ToQueryString());
        #endregion
        Assert.Contains("WHERE \"r\".\"Id\" = @id", query.ToQueryString());
    }

    [Fact]
    public async Task ModelWithoutConfiguration_CanNotBeCreated()
    {
        await using var dbContext = new ContextWithoutConfiguration(CreateOptions(new DbContextOptionsBuilder<ContextWithoutConfiguration>()));

        var exception = Assert.Throws<InvalidOperationException>(() => dbContext.Model);
        Output.WriteLine(exception.Message);
    }

    [Fact]
    public async Task SameEntityTwice_CanNotBeTracked()
    {
        await SaveLemonadeAsync();
        await using var first = CreateDbContext();
        var another = await first.Ingredients.SingleAsync();
        await using var dbContext = CreateDbContext();
        await dbContext.Ingredients.SingleAsync();

        var exception = Assert.Throws<InvalidOperationException>(() => dbContext.Ingredients.Update(another));
        Output.WriteLine(exception.Message);
    }

    [Fact]
    public async Task QueryByHand_AndWithEntityFramework()
    {
        await SaveLemonadeAsync();
        await using var dbContext = CreateDbContext();
        var connection = Connection;
        var found = new List<(Guid Id, string Name)>();
        #region by-hand
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM Recipes WHERE Name = $name";
        command.Parameters.AddWithValue("$name", "Lemonade");

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            found.Add((reader.GetGuid(0), reader.GetString(1)));
        #endregion
        await reader.DisposeAsync();

        var name = RecipeName.CreateObject("Lemonade").Value;
        #region by-ef
        var recipes = await dbContext.Recipes
            .Where(recipe => recipe.Name == name)
            .ToListAsync();
        #endregion

        Assert.Equal(Assert.Single(recipes).Id, Assert.Single(found).Id);
    }

    [Fact]
    public async Task Repository_LoadsWholeAggregate()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();

        Assert.Single((await new EfRecipeRepository(dbContext).GetByIdAsync(id))!.Ingredients);
    }

    [Fact]
    public async Task Seed_RunsOnlyOnce()
    {
        await using var dbContext = CreateDbContext();
        await DbSeeder.SeedAsync(dbContext);
        await DbSeeder.SeedAsync(dbContext);

        Assert.Equal(1, await dbContext.Recipes.CountAsync());
        Assert.Equal(2, await dbContext.Set<RecipeIngredient>().CountAsync());
    }

    [Fact]
    public void ErDiagram_HasAllTables()
    {
        using var dbContext = CreateDbContext();
        var diagram = ErDiagram.Create(dbContext);
        Output.WriteLine(diagram);
        Output.WriteLine(dbContext.Database.GenerateCreateScript());

        Assert.Contains("Ingredients ||--o{ RecipeIngredient : \"Restrict\"", diagram);
    }

    public class ContextWithoutValueGeneratedNever(DbContextOptions options) : CookBookDbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<RecipeIngredient>().Property(entry => entry.Id).ValueGeneratedOnAdd();
        }
    }

    public class ContextWithoutConfiguration(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Recipe> Recipes => Set<Recipe>();
    }
}
