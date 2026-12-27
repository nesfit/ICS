using CookBook.Domain;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Lecture05.Tests;

#region portions
public record Portions
{
    public int From { get; private init; }
    public int To { get; private init; }

    public static Result<Portions> Create(int from, int to)
        => from < 1 || to < from
            ? Result.Failure<Portions>(PortionsErrors.Invalid)
            : Result.Success(new Portions { From = from, To = to });

    public bool IsEnoughFor(int people) => people <= To;
}
#endregion

public static class PortionsErrors
{
    public static Error Invalid => new("Portions.Invalid", "From one person up, the lower number first.");
}

public class Meal
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; init; }
    public required Portions Portions { get; init; }
    public DateOnly CookedOn { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}

public class MealContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Meal> Meals => Set<Meal>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        #region complex-property
        modelBuilder.Entity<Meal>().ComplexProperty(meal => meal.Portions);
        #endregion
    }
}

/// <summary>A value object with two values, and dates in SQLite.</summary>
public sealed class PortionsTests : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly MealContext _dbContext;

    public PortionsTests()
    {
        _connection.Open();
        _dbContext = new MealContext(new DbContextOptionsBuilder().UseSqlite(_connection).Options);
        _dbContext.Database.EnsureCreated();
        _dbContext.AddRange(
            new Meal { Name = "Soup", Portions = Portions.Create(4, 6).Value, CookedOn = new DateOnly(2027, 3, 8) },
            new Meal { Name = "Toast", Portions = Portions.Create(1, 2).Value, CookedOn = new DateOnly(2027, 3, 1) });
        _dbContext.SaveChanges();
        _dbContext.ChangeTracker.Clear();
    }

    [Theory]
    [InlineData(1, 1, true)]
    [InlineData(2, 4, true)]
    [InlineData(0, 4, false)]
    [InlineData(4, 2, false)]
    public void Create_ChecksBothValuesTogether(int from, int to, bool isValid)
        => Assert.Equal(isValid, Portions.Create(from, to).IsSuccess);

    [Fact]
    public async Task ComplexProperty_IsTwoColumns()
    {
        var people = 5;

        #region complex-query
        var meals = await _dbContext.Meals
            .Where(meal => meal.Portions.To >= people)
            .ToListAsync();
        #endregion

        Assert.Equal("Soup", Assert.Single(meals).Name);
        Assert.Equal(Portions.Create(4, 6).Value, meals[0].Portions);
        Assert.Contains("\"Portions_To\" >= @people", _dbContext.Meals.Where(meal => meal.Portions.To >= people).ToQueryString());
    }

    [Fact]
    public async Task DateOnly_CanBeComparedAndSorted()
    {
        var today = new DateOnly(2027, 3, 8);

        var names = await _dbContext.Meals.Where(x => x.CookedOn <= today).OrderBy(x => x.CookedOn).Select(x => x.Name).ToListAsync();

        Assert.Equal(["Toast", "Soup"], names);
    }

    [Fact]
    public async Task DateTimeOffset_CanNotBeComparedNorSorted()
    {
        var now = DateTimeOffset.UtcNow;

        await Assert.ThrowsAsync<InvalidOperationException>(() => _dbContext.Meals.Where(x => x.CreatedAt <= now).ToListAsync());
        await Assert.ThrowsAsync<NotSupportedException>(() => _dbContext.Meals.OrderBy(x => x.CreatedAt).ToListAsync());
    }

    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}
