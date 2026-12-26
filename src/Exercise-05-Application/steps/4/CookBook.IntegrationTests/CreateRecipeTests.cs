using CookBook.Application.Recipes;
using CookBook.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class CreateRecipeTests(ITestOutputHelper output) : ServiceTest(output)
{
    [Fact]
    public async Task Create_ValidRequest_SavesRecipeWithIngredients()
    {
        var request = CreateRequest(Data.Lemon.Id, Data.Sugar.Id);

        await using var dbContext = CreateDbContext();
        var result = await CreateRecipeService(dbContext).CreateAsync(request);

        Assert.True(result.IsSuccess);
        await using var anotherContext = CreateDbContext();
        var saved = await new EfRecipeRepository(anotherContext).GetByIdAsync(result.Value);
        Assert.Equal(2, saved!.Ingredients.Count);
    }

    [Fact]
    public async Task Create_UnknownIngredient_ReturnsErrorAndSavesNothing()
    {
        var request = CreateRequest(Data.Lemon.Id, Guid.NewGuid());

        await using var dbContext = CreateDbContext();
        var result = await CreateRecipeService(dbContext).CreateAsync(request);

        Assert.Equal("Ingredients.NotFound", result.Error.Code);
        Assert.Equal(5, await dbContext.Recipes.CountAsync());
    }

    [Fact]
    public async Task Create_WithoutIngredients_ReturnsErrorOfTheDomain()
    {
        await using var dbContext = CreateDbContext();
        var result = await CreateRecipeService(dbContext).CreateAsync(CreateRequest());

        Assert.Equal("Recipes.MinimumNumberOfIngredientsRequired", result.Error.Code);
    }

    #region one-query
    [Fact]
    public async Task Create_MoreIngredients_AreCheckedByOneQuery()
    {
        var request = CreateRequest(Data.Lemon.Id, Data.Water.Id, Data.Sugar.Id);

        await using var dbContext = CreateDbContext();
        await CreateRecipeService(dbContext).CreateAsync(request);

        Assert.Single(Commands, command => command.Contains("SELECT"));
    }
    #endregion

    private static RecipeCreateRequest CreateRequest(params Guid[] ingredientIds)
        => new(TestData.Name("Sweet lemonade"), TestData.Minutes(5), [.. ingredientIds.Select(TestData.Entry)]);
}
