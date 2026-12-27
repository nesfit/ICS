using System.Data.Common;
using Lecture12.Patterns;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace Lecture12.Tests;

public class Creating
{
    [Fact]
    public void A_child_decides_what_is_created()
    {
        Assert.Equal("# Soup", new ExportToMarkdown().Run(new Recipe("Soup", 30, [])));
    }

    [Fact]
    public void One_factory_creates_objects_that_belong_together()
    {
        Assert.Equal("3", ReadSum(SqliteFactory.Instance));
    }

    #region abstract-factory
    private static string? ReadSum(DbProviderFactory factory)
    {
        using var connection = factory.CreateConnection()!;
        connection.ConnectionString = "Data Source=:memory:";
        connection.Open();

        using var command = factory.CreateCommand()!;
        command.Connection = connection;
        command.CommandText = "SELECT 1 + 2";
        return command.ExecuteScalar()?.ToString();
    }
    #endregion

    [Fact]
    public void Builder_sets_only_what_matters()
    {
        #region builder-use
        var recipe = new RecipeBuilder()
            .Named("Lemonade")
            .With("water")
            .With("lemon")
            .Build();
        #endregion

        Assert.Equal("Lemonade", recipe.Name);
        Assert.Equal(30, recipe.Minutes);
        Assert.Equal(["water", "lemon"], recipe.Ingredients);
    }

    [Fact]
    public void The_classic_singleton_is_shared_by_everybody()
    {
        try
        {
            Settings.Instance.Language = "cs";
            Assert.Equal("cs", Settings.Instance.Language);
        }
        finally
        {
            Settings.Instance.Language = "en";
        }
    }

    [Fact]
    public void A_container_keeps_one_object_but_a_test_has_its_own_container()
    {
        var services = new ServiceCollection();
        services.AddSingleton<Clock>();
        using var first = services.BuildServiceProvider();
        using var second = services.BuildServiceProvider();

        Assert.Same(first.GetRequiredService<Clock>(), first.GetRequiredService<Clock>());
        Assert.NotSame(first.GetRequiredService<Clock>(), second.GetRequiredService<Clock>());
    }

    private class Clock;
}
