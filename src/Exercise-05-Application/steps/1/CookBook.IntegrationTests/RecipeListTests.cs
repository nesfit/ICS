using CookBook.Application.Recipes;

namespace CookBook.IntegrationTests;

public class RecipeListTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task GetList_ReturnsAllRecipesWithNumberOfIngredients()
    {
        await using var dbContext = CreateDbContext();

        var recipes = await new RecipeService(dbContext).GetListAsync();

        Assert.Equal(5, recipes.Count);
        Assert.Equal(3, recipes.Single(recipe => recipe.Name == "Lemon cake").IngredientCount);
    }

    [Fact]
    public async Task GetList_SendsOneQuery()
    {
        await using var dbContext = CreateDbContext();

        await new RecipeService(dbContext).GetListAsync();

        Assert.Single(Commands);
    }
}
