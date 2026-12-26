using Microsoft.EntityFrameworkCore;

namespace CookBook.IntegrationTests;

public class MigrationTests(ITestOutputHelper output) : SqliteTest(output)
{
    [Fact]
    public async Task Model_HasNoChangesWithoutMigration()
    {
        await using var dbContext = CreateDbContext();

        Assert.False(dbContext.Database.HasPendingModelChanges());
    }

    [Fact]
    public async Task TwoIngredients_WithSameName_AreRefused()
    {
        await using var dbContext = CreateDbContext();
        dbContext.AddRange(TestData.CreateIngredient("Lemon"), TestData.CreateIngredient("Lemon"));

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }
}
