using Xunit;

namespace Lecture02.Tests;

#region record
public record Person(string FirstName, string LastName);
#endregion

#region struct
public readonly struct Point(int x, int y)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public void Deconstruct(out int x, out int y) => (x, y) = (X, Y);
}
#endregion

#region flags
[Flags]
public enum Diet
{
    None = 0,
    Vegan = 1,
    GlutenFree = 2,
    LactoseFree = 4
}
#endregion

#region extension
public static class StringExtensions
{
    extension(string text)
    {
        public bool IsBlank => string.IsNullOrWhiteSpace(text);

        public string Shorten(int length)
            => text.Length <= length ? text : text[..length] + "…";
    }
}
#endregion

#region extension-classic
public static class ClassicExtensions
{
    public static string Shout(this string text) => text.ToUpper() + "!";
}
#endregion

public class DataTypes
{
    [Fact]
    public void Records()
    {
        #region record-use
        var mads = new Person("Mads", "Nielsen");
        var other = mads with { LastName = "Torgersen" };    // a changed copy
        var back = other with { LastName = "Nielsen" };

        Assert.Equal(mads, back);                            // same values
        Assert.NotSame(mads, back);                          // two objects
        Assert.Equal("Person { FirstName = Mads, LastName = Nielsen }", mads.ToString());
        #endregion
    }

    [Fact]
    public void RecordWithList()
    {
        #region record-list
        var a = new Menu("Monday", ["Soup"]);
        var b = new Menu("Monday", ["Soup"]);

        Assert.NotEqual(a, b);      // lists are compared by reference
        #endregion
    }

    #region record-list-type
    private record Menu(string Day, List<string> Meals);
    #endregion

    [Fact]
    public void Structs()
    {
        #region struct-use
        var a = new Point(1, 2);
        var b = a;                  // copies all the data
        Point zero = default;       // the constructor does not run

        Assert.Equal(1, b.X);
        Assert.Equal(0, zero.X);
        #endregion
    }

    [Fact]
    public void Flags()
    {
        #region flags-use
        var diet = Diet.Vegan | Diet.GlutenFree;

        Assert.True(diet.HasFlag(Diet.Vegan));
        Assert.Equal("Vegan, GlutenFree", diet.ToString());
        #endregion
    }

    #region tuple
    static (int Min, int Max) FindRange(int[] numbers)
        => (numbers.Min(), numbers.Max());
    #endregion

    [Fact]
    public void Tuples()
    {
        #region tuple-use
        var range = FindRange([3, 1, 2]);
        Assert.Equal(1, range.Min);

        var (min, max) = FindRange([3, 1, 2]);     // deconstruction
        Assert.Equal(3, max);

        var (x, y) = new Point(1, 2);              // works for any type with Deconstruct
        #endregion

        Assert.Equal((1, 1, 2), (min, x, y));
    }

    [Fact]
    public void Extensions()
    {
        #region extension-use
        Assert.True("  ".IsBlank);
        Assert.Equal("Lemon…", "Lemonade".Shorten(5));
        #endregion

        Assert.Equal("SOUP!", "soup".Shout());
    }
}
