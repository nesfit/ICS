using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Infrastructure.Repositories;

namespace CookBook.IntegrationTests;

public class RecipeRepositoryTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task GetById_ReturnsRecipeWithIngredients()
    {
        var recipe = await SaveLemonadeAsync();

        await using var dbContext = CreateDbContext();
        var loaded = await new EfRecipeRepository(dbContext).GetByIdAsync(recipe.Id);

        Assert.NotNull(loaded);
        Assert.Single(loaded.Ingredients);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNull()
    {
        await using var dbContext = CreateDbContext();

        Assert.Null(await new EfRecipeRepository(dbContext).GetByIdAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task AddIngredient_ToSavedRecipe_IsSaved()
    {
        var recipe = await SaveLemonadeAsync();
        var sugar = TestData.CreateIngredient("Sugar");

        // Load, let the domain decide, save. Nobody calls Update.
        await using (var dbContext = CreateDbContext())
        {
            var loaded = await new EfRecipeRepository(dbContext).GetByIdAsync(recipe.Id);
            var result = loaded!.AddIngredient(sugar.Id, IngredientAmount.CreateObject(20).Value, MeasurementUnit.G);
            Assert.True(result.IsSuccess);

            dbContext.Ingredients.Add(sugar);
            await dbContext.SaveChangesAsync();
        }

        await using var anotherContext = CreateDbContext();
        var saved = await new EfRecipeRepository(anotherContext).GetByIdAsync(recipe.Id);
        Assert.Equal(2, saved!.Ingredients.Count);
    }

    private async Task<Recipe> SaveLemonadeAsync()
    {
        var lemon = TestData.CreateIngredient("Lemon");
        var recipe = TestData.CreateRecipe("Lemonade", lemon);

        await using var dbContext = CreateDbContext();
        dbContext.Ingredients.Add(lemon);
        new EfRecipeRepository(dbContext).Add(recipe);
        await dbContext.SaveChangesAsync();
        return recipe;
    }
}
