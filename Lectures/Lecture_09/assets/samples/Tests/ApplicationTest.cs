using CookBook.Infrastructure;
using Lecture09.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Lecture09.Tests;

/// <summary>
/// The services of the application above a database in memory, every test has its own.
/// </summary>
public abstract class ApplicationTest : IDisposable
{
    // The database exists as long as at least one connection is open.
    private readonly SqliteConnection _connection;

    protected ServiceProvider Services { get; }
    protected INavigationService Navigation { get; } = Substitute.For<INavigationService>();

    protected ApplicationTest()
    {
        var connectionString = $"Data Source={Guid.NewGuid()};Mode=Memory;Cache=Shared";
        _connection = new SqliteConnection(connectionString);
        _connection.Open();

        var services = new ServiceCollection();
        MauiProgram.AddServices(services, connectionString);
        services.AddSingleton(Navigation);
        Services = services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

        using var scope = Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CookBookDbContext>();
        dbContext.Database.Migrate();
        SampleData.Add(dbContext);
    }

    public void Dispose()
    {
        Services.Dispose();
        _connection.Dispose();
    }
}
