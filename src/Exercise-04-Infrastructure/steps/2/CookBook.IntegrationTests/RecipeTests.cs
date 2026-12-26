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
