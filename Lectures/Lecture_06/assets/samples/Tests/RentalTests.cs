namespace Lecture06.Tests;

public class RentalTests
{
    private record Rental(DateOnly From, DateOnly To);

    private static readonly Rental[] rentals = [new(Day(5), Day(10))];

    // The rental is from the 5th to the 10th, and the item is free again on the day it is returned.
    [Theory]
    [InlineData(1, 5, false)]
    [InlineData(10, 12, false)]
    [InlineData(1, 6, true)]
    [InlineData(9, 12, true)]
    [InlineData(6, 8, true)]
    [InlineData(1, 12, true)]
    public void IsOccupied_FindsOverlap(int fromDay, int toDay, bool expected)
    {
        var (from, to) = (Day(fromDay), Day(toDay));

        #region overlap
        bool isOccupied = rentals.Any(rental => rental.From < to && from < rental.To);
        #endregion

        Assert.Equal(expected, isOccupied);
    }

    private static DateOnly Day(int day) => new(2027, 5, day);
}
