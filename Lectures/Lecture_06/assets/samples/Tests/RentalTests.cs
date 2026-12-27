using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Lecture06.Tests;

/// <summary>Is the item free? The rule of the project: the first and the last day both count, a returned item is free.</summary>
public sealed class RentalTests : IDisposable
{
    private class Rental
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public DateOnly From { get; init; }
        public DateOnly To { get; init; }
        public List<RentalItem> Items { get; init; } = [];
        public bool IsClosed => Items.All(item => item.ReturnedOn != null);
    }

    private class RentalItem
    {
        public Guid Id { get; init; } = Guid.NewGuid();
        public Guid EquipmentId { get; init; }
        public DateOnly? ReturnedOn { get; init; }
    }

    private class RentalContext(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Rental> Rentals => Set<Rental>();
    }

    private readonly Guid _bike = Guid.NewGuid();
    private readonly Guid _returnedTent = Guid.NewGuid();
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly RentalContext dbContext;

    public RentalTests()
    {
        _connection.Open();
        dbContext = new RentalContext(new DbContextOptionsBuilder().UseSqlite(_connection).Options);
        dbContext.Database.EnsureCreated();
        dbContext.Add(new Rental
        {
            From = Day(5),
            To = Day(10),
            Items = [new() { EquipmentId = _bike }, new() { EquipmentId = _returnedTent, ReturnedOn = Day(6) }]
        });
        dbContext.SaveChanges();
    }

    private async Task<bool> IsTakenAsync(Guid equipmentId, DateOnly from, DateOnly to)
    {
        #region overlap
        bool isTaken = await dbContext.Rentals.AnyAsync(rental =>
            rental.From <= to && from <= rental.To
            && rental.Items.Any(item => item.EquipmentId == equipmentId && item.ReturnedOn == null));
        #endregion

        return isTaken;
    }

    [Theory]
    [InlineData(1, 4, false)]
    [InlineData(1, 5, true)]
    [InlineData(9, 12, true)]
    [InlineData(6, 8, true)]
    [InlineData(1, 12, true)]
    [InlineData(10, 10, true)]
    [InlineData(11, 12, false)]
    public async Task IsTaken_FindsOverlap(int from, int to, bool expected)
        => Assert.Equal(expected, await IsTakenAsync(_bike, Day(from), Day(to)));

    [Fact]
    public async Task IsTaken_ReturnedItem_IsFree()
        => Assert.False(await IsTakenAsync(_returnedTent, Day(6), Day(8)));

    [Fact]
    public async Task ComputedProperty_CanNotBecomeSql()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => dbContext.Rentals.Where(rental => rental.IsClosed).ToListAsync());

        var closed = await dbContext.Rentals.Where(rental => rental.Items.All(item => item.ReturnedOn != null)).ToListAsync();
        Assert.Empty(closed);
    }

    private static DateOnly Day(int day) => new(2027, 5, day);

    public void Dispose()
    {
        dbContext.Dispose();
        _connection.Dispose();
    }
}
