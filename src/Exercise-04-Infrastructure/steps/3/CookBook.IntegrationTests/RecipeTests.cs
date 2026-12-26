using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class RecipeTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task SavedRecipe_ReadByAnotherContext_HasSameValueObjects()
    {
        var recipe = await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        var loaded = await dbContext.Recipes.SingleAsync(r => r.Id == recipe.Id);

        Assert.Equal(recipe.Name, loaded.Name);
        Assert.Equal(recipe.Duration, loaded.Duration);
    }

    [Fact]
    public async Task Ingredients_WithoutInclude_AreEmpty()
    {
        var recipe = await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        var loaded = await dbContext.Recipes.SingleAsync(r => r.Id == recipe.Id);

        Assert.Empty(loaded.Ingredients);
    }

    [Fact]
    public async Task Ingredients_WithInclude_AreLoaded()
    {
        var recipe = await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        var loaded = await dbContext.Recipes.Include(r => r.Ingredients).SingleAsync(r => r.Id == recipe.Id);

        var entry = Assert.Single(loaded.Ingredients);
        Assert.Equal(recipe.Ingredients.Single().Amount, entry.Amount);
    }

    [Fact]
    public async Task DeleteIngredient_UsedInRecipe_IsRefused()
    {
        await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        dbContext.Remove(await dbContext.Ingredients.SingleAsync());

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task DeleteRecipe_DeletesItsEntriesAndKeepsIngredient()
    {
        await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        dbContext.Remove(await dbContext.Recipes.SingleAsync());
        await dbContext.SaveChangesAsync();

        Assert.Equal(0, await dbContext.Set<RecipeIngredient>().CountAsync());
        Assert.Equal(1, await dbContext.Ingredients.CountAsync());
    }

    private async Task<Recipe> SaveLemonadeAsync()
    {
        var lemon = TestData.CreateIngredient("Lemon");
        var recipe = TestData.CreateRecipe("Lemonade", lemon);

        await using var dbContext = CreateDbContext();
        dbContext.AddRange(lemon, recipe);
        await dbContext.SaveChangesAsync();
        return recipe;
    }
}
