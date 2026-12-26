using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Tests;

public class SavingTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task Add_IsSentBySaveChanges()
    {
        await using var dbContext = CreateDbContext();
        #region add
        var lemon = Ingredient.Create("Lemon").Value;
        var lemonade = CreateRecipe("Lemonade", lemon);

        dbContext.Ingredients.Add(lemon);
        dbContext.Recipes.Add(lemonade);
        await dbContext.SaveChangesAsync();
        #endregion

        Assert.Equal(3, Commands.Count(command => command.Contains("INSERT INTO")));
    }

    [Fact]
    public async Task States()
    {
        await using var dbContext = CreateDbContext();
        #region states
        var lemon = Ingredient.Create("Lemon").Value;
        Assert.Equal(EntityState.Detached, dbContext.Entry(lemon).State);

        dbContext.Ingredients.Add(lemon);
        Assert.Equal(EntityState.Added, dbContext.Entry(lemon).State);

        await dbContext.SaveChangesAsync();
        Assert.Equal(EntityState.Unchanged, dbContext.Entry(lemon).State);
        #endregion
    }

    [Fact]
    public async Task Rename_WithoutUpdate_IsSaved()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region rename
        var recipe = await dbContext.Recipes.SingleAsync(recipe => recipe.Id == id);
        recipe.UpdateName(RecipeName.CreateObject("Best lemonade").Value);
        await dbContext.SaveChangesAsync();
        #endregion

        var update = Assert.Single(Commands, command => command.Contains("UPDATE"));
        Assert.Contains("SET \"Name\" = @p0", update);
        Assert.DoesNotContain("Duration", update);
    }

    [Fact]
    public async Task ThreeChanges_AreOneUpdate()
    {
        var id = (await SaveLemonadeAsync()).Id;
        await using var dbContext = CreateDbContext();
        #region three-changes
        var recipe = await dbContext.Recipes.SingleAsync(recipe => recipe.Id == id);
        recipe.UpdateName(RecipeName.CreateObject("Lemonade 2").Value);
        recipe.UpdateName(RecipeName.CreateObject("Lemonade 3").Value);
        recipe.UpdateName(RecipeName.CreateObject("Lemonade").Value);
        await dbContext.SaveChangesAsync();
        #endregion

        Assert.DoesNotContain(Commands, command => command.Contains("UPDATE"));
    }

    [Fact]
    public async Task SaveChanges_IsOneTransaction()
    {
        await using (var dbContext = CreateDbContext())
        {
            dbContext.AddRange(Ingredient.Create("Lemon").Value, Ingredient.Create("Water").Value, Ingredient.Create("Lemon").Value);
            await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
        }

        await using var anotherContext = CreateDbContext();
        Assert.Equal(0, await anotherContext.Ingredients.CountAsync());
    }

    [Fact]
    public async Task DeleteUsedIngredient_IsRefused()
    {
        await SaveLemonadeAsync();
        await using var dbContext = CreateDbContext();
        async Task ActAsync()
        {
            #region delete-used
            var lemon = await dbContext.Ingredients.SingleAsync(item => item.Name == "Lemon");
            dbContext.Ingredients.Remove(lemon);
            await dbContext.SaveChangesAsync();
            #endregion
        }

        var exception = await Assert.ThrowsAsync<DbUpdateException>(ActAsync);
        Assert.Equal("SQLite Error 19: 'FOREIGN KEY constraint failed'.", exception.InnerException!.Message);
    }

    [Fact]
    public async Task DeleteRecipe_DeletesEntries()
    {
        await SaveLemonadeAsync();
        await using var dbContext = CreateDbContext();
        dbContext.Recipes.Remove(await dbContext.Recipes.SingleAsync());
        await dbContext.SaveChangesAsync();

        Assert.Equal(0, await dbContext.Set<RecipeIngredient>().CountAsync());
        Assert.Equal(1, await dbContext.Ingredients.CountAsync());
    }
}
