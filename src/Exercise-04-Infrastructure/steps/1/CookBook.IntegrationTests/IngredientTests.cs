using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class IngredientTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task SavedIngredient_ReadByAnotherContext_HasSameName()
    {
        var lemon = TestData.CreateIngredient("Lemon");
        await using (var dbContext = CreateDbContext())
        {
            dbContext.Ingredients.Add(lemon);
            await dbContext.SaveChangesAsync();
        }

        await using var anotherContext = CreateDbContext();
        var loaded = await anotherContext.Ingredients.SingleAsync(ingredient => ingredient.Id == lemon.Id);

        Assert.Equal("Lemon", loaded.Name);
        Assert.NotSame(lemon, loaded);
    }
}
