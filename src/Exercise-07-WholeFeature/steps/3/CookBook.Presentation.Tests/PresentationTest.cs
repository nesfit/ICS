using CookBook.Infrastructure;
using CookBook.Presentation.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Presentation.Tests;

/// <summary>
/// The real services above a database in memory, every test has its own. Only the navigation is a substitute, it needs a window.
/// </summary>
public abstract class PresentationTest : IDisposable
{
    // The database exists as long as at least one connection is open.
    private readonly SqliteConnection _connection;

    protected ServiceProvider Services { get; }
    protected INavigationService Navigation { get; } = Substitute.For<INavigationService>();

    protected PresentationTest()
    {
        var connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";
        _connection = new SqliteConnection(connectionString);
        _connection.Open();

        var services = new ServiceCollection();
        services.AddLogging();
        MauiProgram.AddServices(services, connectionString);
        services.AddSingleton(Navigation);
        services.AddSingleton<TimeProvider>(new FixedTime());
        Services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CookBookDbContext>();
        dbContext.Database.Migrate();
        SampleData.AddToEmptyDatabase(dbContext);
    }

    /// <summary>Every operation with recipes now ends with an exception, as if the file was damaged.</summary>
    protected void BreakDatabase() => Execute("ALTER TABLE Recipes RENAME TO Broken");

    protected void RepairDatabase() => Execute("ALTER TABLE Broken RENAME TO Recipes");

    private void Execute(string sql)
    {
        using var command = _connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }

    public void Dispose()
    {
        Services.Dispose();
        _connection.Dispose();
        GC.SuppressFinalize(this);
    }
}
