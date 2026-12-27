using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class DeleteIngredientTests(ITestOutputHelper output) : ServiceTest(output)
{
    [Fact]
    public async Task Delete_UnusedIngredient_DeletesIt()
    {
        await using var dbContext = CreateDbContext();
        var result = await CreateIngredientService(dbContext).DeleteAsync(Data.Sugar.Id);

        Assert.True(result.IsSuccess);
        await using var anotherContext = CreateDbContext();
        Assert.False(await anotherContext.Ingredients.AnyAsync(ingredient => ingredient.Id == Data.Sugar.Id));
    }

    #region used
    [Fact]
    public async Task Delete_UsedIngredient_ReturnsErrorWithNumberOfRecipes()
    {
        await using var dbContext = CreateDbContext();
        var result = await CreateIngredientService(dbContext).DeleteAsync(Data.Lemon.Id);

        Assert.Equal("Ingredients.IsUsed", result.Error.Code);
        Assert.Contains("recipes: 2", result.Error.Message);
    }
    #endregion

    [Fact]
    public async Task Delete_UnknownIngredient_ReturnsError()
    {
        await using var dbContext = CreateDbContext();
        var result = await CreateIngredientService(dbContext).DeleteAsync(Guid.NewGuid());

        Assert.Equal("Ingredients.NotFound", result.Error.Code);
    }
}
