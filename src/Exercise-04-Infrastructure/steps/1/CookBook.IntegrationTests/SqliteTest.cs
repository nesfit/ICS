using CookBook.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CookBook.IntegrationTests;

/// <summary>
/// Every test has its own database in memory. The SQL is in the output of the test.
/// </summary>
public abstract class SqliteTest : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly ITestOutputHelper _output;

    protected SqliteTest(ITestOutputHelper output)
    {
        _output = output;
        _connection.Open();

        using var dbContext = CreateDbContext();
        dbContext.Database.EnsureCreated();
    }

    protected CookBookDbContext CreateDbContext()
        => new(new DbContextOptionsBuilder<CookBookDbContext>()
            .UseSqlite(_connection)
            .LogTo(_output.WriteLine, LogLevel.Information)
            .EnableSensitiveDataLogging()
            .Options);

    public void Dispose() => _connection.Dispose();
}
