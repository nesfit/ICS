using CookBook.Infrastructure;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CookBook.IntegrationTests;

/// <summary>
/// Every test has its own database in memory, filled with <see cref="TestData"/>.
/// The SQL is in the output of the test, and also in <see cref="Commands"/>.
/// </summary>
public abstract class SqliteTest : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly ITestOutputHelper _output;
    private readonly bool _isReady;

    protected TestData Data { get; } = new();

    /// <summary>SQL commands sent by the test.</summary>
    protected List<string> Commands { get; } = [];

    protected SqliteTest(ITestOutputHelper output)
    {
        _output = output;
        _connection.Open();

        using var dbContext = CreateDbContext();
        dbContext.Database.Migrate();
        dbContext.AddRange(Data.Ingredients);
        dbContext.AddRange(Data.Recipes);
        dbContext.SaveChanges();

        _isReady = true;
    }

    protected CookBookDbContext CreateDbContext()
        => new(new DbContextOptionsBuilder<CookBookDbContext>()
            .UseSqlite(_connection)
            .LogTo(Log, [RelationalEventId.CommandExecuted])
            .EnableSensitiveDataLogging()
            .Options);

    // Migrations and saving of the test data would only be in the way.
    private void Log(string command)
    {
        if (!_isReady)
            return;

        Commands.Add(command);
        _output.WriteLine(command);
    }

    public void Dispose() => _connection.Dispose();
}
