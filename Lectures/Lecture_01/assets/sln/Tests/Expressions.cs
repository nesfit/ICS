using Xunit;

namespace Tests;

public class Expressions
{
    #region umbrella
    static bool UseUmbrella(bool rainy, bool sunny, bool windy)
        => !windy && (rainy || sunny);
    #endregion

    [Fact]
    public void Umbrella()
    {
        Assert.True(UseUmbrella(rainy: true, sunny: false, windy: false));
        Assert.False(UseUmbrella(rainy: true, sunny: false, windy: true));
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("Tea", true)]
    public void ShortCircuit(string? name, bool expected)
    {
        #region short-circuit
        // The right side runs only if the left side is true.
        var hasName = name is not null && name.Length > 0;
        #endregion

        Assert.Equal(expected, hasName);
    }

    [Fact]
    public void Assignment()
    {
        #region assignment
        int a, b;
        a = b = 3;                       // right to left: a = (b = 3)
        a += 2;                          // a = a + 2

        Assert.Equal(1, 8 / 4 / 2);      // left to right: (8 / 4) / 2
        Assert.Equal(3, b++);            // returns the old value
        Assert.Equal(5, ++b);            // returns the new value
        #endregion

        Assert.Equal(5, a);
    }
}
