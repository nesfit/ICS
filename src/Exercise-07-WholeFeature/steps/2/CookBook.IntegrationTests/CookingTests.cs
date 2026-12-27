using CookBook.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class CookingTests(ITestOutputHelper output) : SqliteTest(output)
{
    private static readonly DateOnly Today = new(2027, 4, 26);

    [Fact]
    public async Task Cooking_IsLoadedWithTheRecipe()
    {
        await MarkFirstRecipeAsync();

        await using var dbContext = CreateDbContext();
        var recipe = await new EfRecipeRepository(dbContext).GetByIdAsync(Data.Recipes[0].Id);

        Assert.Equal(Today, Assert.Single(recipe!.Cookings).Day);
    }

    [Fact]
    public async Task SameDay_FromTwoWindows_IsRefusedByTheDatabase()
    {
        // Both windows load the recipe before the other one saves it.
        await using var dbContext = CreateDbContext();
        var recipe = await new EfRecipeRepository(dbContext).GetByIdAsync(Data.Recipes[0].Id);
        await MarkFirstRecipeAsync();

        Assert.True(recipe!.MarkCooked(Today, Today).IsSuccess);

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    private async Task MarkFirstRecipeAsync()
    {
        await using var dbContext = CreateDbContext();
        var recipe = await new EfRecipeRepository(dbContext).GetByIdAsync(Data.Recipes[0].Id);
        recipe!.MarkCooked(Today, Today);
        await dbContext.SaveChangesAsync();
    }
}
