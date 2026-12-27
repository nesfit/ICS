using CookBook.Domain;

namespace CookBook.IntegrationTests;

public class RecipeDetailTests(ITestOutputHelper output) : ServiceTest(output)
{
    [Fact]
    public async Task GetDetail_ReturnsNamesOfIngredients_WithOneQuery()
    {
        await using var dbContext = CreateDbContext();

        var result = await CreateRecipeService(dbContext).GetDetailAsync(Data.Recipes[0].Id);

        Assert.Equal("Lemonade", result.Value.Name);
        Assert.Equal(["Lemon", "Water"], result.Value.Ingredients.Select(ingredient => ingredient.Name).Order());
        Assert.Empty(result.Value.CookedDays);
        Assert.Single(Commands);
    }

    [Fact]
    public async Task MarkCooked_Yesterday_IsInTheDetail()
    {
        Assert.True((await MarkCookedAsync(FixedTime.Today.AddDays(-1))).IsSuccess);
        Assert.True((await MarkCookedAsync(FixedTime.Today)).IsSuccess);

        await using var dbContext = CreateDbContext();
        var detail = await CreateRecipeService(dbContext).GetDetailAsync(Data.Recipes[0].Id);

        Assert.Equal([FixedTime.Today, FixedTime.Today.AddDays(-1)], detail.Value.CookedDays);
    }

    // The second call has its own context, so this fails when the repository does not load the history.
    [Fact]
    public async Task MarkCooked_TwiceOnTheSameDay_ReturnsErrorOfTheDomain()
    {
        await MarkCookedAsync(FixedTime.Today);

        var result = await MarkCookedAsync(FixedTime.Today);

        Assert.Equal("Recipes.CookedTwice", result.Error.Code);
    }

    [Fact]
    public async Task MarkCooked_Tomorrow_ReturnsErrorOfTheDomain()
    {
        var result = await MarkCookedAsync(FixedTime.Today.AddDays(1));

        Assert.Equal("Recipes.CookedInTheFuture", result.Error.Code);
    }

    [Fact]
    public async Task UnknownRecipe_ReturnsError()
    {
        await using var dbContext = CreateDbContext();
        var service = CreateRecipeService(dbContext);

        Assert.Equal("Recipes.NotFound", (await service.GetDetailAsync(Guid.NewGuid())).Error.Code);
        Assert.Equal("Recipes.NotFound", (await service.MarkCookedAsync(Guid.NewGuid(), FixedTime.Today)).Error.Code);
    }

    private async Task<Result> MarkCookedAsync(DateOnly day)
    {
        await using var dbContext = CreateDbContext();
        return await CreateRecipeService(dbContext).MarkCookedAsync(Data.Recipes[0].Id, day);
    }
}
