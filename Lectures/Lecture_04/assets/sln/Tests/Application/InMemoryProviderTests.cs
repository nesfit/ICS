using Examples.Domain;
using Examples.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lecture04.Tests.Application;

/// <summary>
/// Why the EF Core InMemory provider is not used in the course.
/// </summary>
public class InMemoryProviderTests : SqliteTest
{
    // An ingredient that is not in the database.
    private readonly Recipe _recipe = TestData.CreateRecipe(new Ingredient("Unicorn"));

    [Fact]
    public async Task Sqlite_RefusesAnUnknownIngredient()
    {
        await using var sqlite = CreateDbContext();

        #region sqlite
        sqlite.Add(_recipe);

        await Assert.ThrowsAsync<DbUpdateException>(() => sqlite.SaveChangesAsync());
        #endregion
    }

    [Fact]
    public async Task InMemory_SavesNonsense()
    {
        await using var inMemory = new CookBookDbContext(
            new DbContextOptionsBuilder<CookBookDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

        #region in-memory
        inMemory.Add(_recipe);

        await inMemory.SaveChangesAsync(); // passes, the ingredient does not exist
        #endregion
        Assert.Empty(inMemory.Ingredients);
    }

    [Fact]
    public async Task InMemory_DoesNotSupportSql()
    {
        await using var inMemory = new CookBookDbContext(
            new DbContextOptionsBuilder<CookBookDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);

        await Assert.ThrowsAsync<InvalidOperationException>(() => inMemory.Database.ExecuteSqlRawAsync("SELECT 1"));
        await Assert.ThrowsAsync<InvalidOperationException>(() => inMemory.Database.BeginTransactionAsync());
        await Assert.ThrowsAsync<InvalidOperationException>(() => inMemory.Database.MigrateAsync());
    }
}
