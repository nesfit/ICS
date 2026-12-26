using Microsoft.Extensions.DependencyInjection;

namespace Lecture09.Tests;

public class LifetimeTests
{
    private class Clock;

    private class Database : IDisposable
    {
        public bool IsDisposed { get; private set; }
        public void Dispose() => IsDisposed = true;
    }

    private class Screen;

    private class Cache(Database database)
    {
        public Database Database => database;
    }

    [Fact]
    public void EveryLifetime_HasItsOwnRule()
    {
        var services = new ServiceCollection();
        #region register
        services.AddSingleton<Clock>();
        services.AddScoped<Database>();
        services.AddTransient<Screen>();
        #endregion
        using var provider = services.BuildServiceProvider();

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();
        T A<T>() where T : notnull => first.ServiceProvider.GetRequiredService<T>();
        T B<T>() where T : notnull => second.ServiceProvider.GetRequiredService<T>();

        Assert.Same(A<Clock>(), B<Clock>());
        Assert.Same(A<Database>(), A<Database>());
        Assert.NotSame(A<Database>(), B<Database>());
        Assert.NotSame(A<Screen>(), A<Screen>());
    }

    [Fact]
    public void ScopeDisposesWhatItCreated()
    {
        var services = new ServiceCollection();
        services.AddScoped<Database>();
        using var provider = services.BuildServiceProvider();

        var scope = provider.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<Database>();
        scope.Dispose();

        Assert.True(database.IsDisposed);
    }

    [Fact]
    public void Singleton_KeepsAScopedServiceForever_WithoutAWarning()
    {
        var services = new ServiceCollection();
        services.AddSingleton<Cache>();
        services.AddScoped<Database>();
        using var provider = services.BuildServiceProvider();

        using var first = provider.CreateScope();
        using var second = provider.CreateScope();

        Assert.Same(
            first.ServiceProvider.GetRequiredService<Cache>().Database,
            second.ServiceProvider.GetRequiredService<Cache>().Database);
    }

    [Fact]
    public void ValidationFindsIt()
    {
        var services = new ServiceCollection();
        services.AddSingleton<Cache>();
        services.AddScoped<Database>();

        var exception = Assert.Throws<AggregateException>(() => services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true }));

        Assert.Contains("Cannot consume scoped service", exception.Message);
        Assert.Contains("from singleton", exception.Message);
    }

    [Fact]
    public void ValidationFindsAForgottenRegistration()
    {
        var services = new ServiceCollection();
        services.AddSingleton<Cache>();

        var exception = Assert.Throws<AggregateException>(() => services.BuildServiceProvider(
            new ServiceProviderOptions { ValidateOnBuild = true }));

        Assert.Contains("Unable to resolve service for type", exception.Message);
    }

    [Fact]
    public void MauiDoesNotValidateByDefault()
    {
        var builder = Microsoft.Maui.Hosting.MauiApp.CreateBuilder(useDefaults: false);
        builder.Services.AddSingleton<Cache>();
        builder.Services.AddScoped<Database>();

        using var app = builder.Build();

        Assert.NotNull(app.Services.GetRequiredService<Cache>().Database);
        Assert.NotNull(app.Services.GetRequiredService<Database>());
    }
}
