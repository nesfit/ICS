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
}
