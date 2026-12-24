using Xunit;

namespace Tests;

public class Nulls
{
    [Fact]
    public void NullableValue()
    {
        #region nullable-value
        int? rating = null;              // int can not be null, int? can

        Assert.False(rating.HasValue);
        Assert.Equal(0, rating ?? 0);    // value to use instead of null

        rating = 5;
        Assert.Equal(5, rating.Value);
        #endregion
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("Soup", 4)]
    public void NullableReference(string? text, int expected)
        => Assert.Equal(expected, Length(text));

    #region nullable-reference
    static int Length(string? text)      // the caller may pass null
    {
        // return text.Length;           // warning CS8602: may be null here

        if (text is null)
            return 0;

        return text.Length;              // the compiler knows it is not null
    }
    #endregion

    [Fact]
    public void Operators()
    {
        #region operators
        string? name = null;

        int? length = name?.Length;      // null instead of an exception
        string label = name ?? "unnamed";
        name ??= "Soup";                 // assigns only if name is null

        Assert.Null(length);
        Assert.Equal("unnamed", label);
        Assert.Equal("Soup", name);
        #endregion
    }
}
