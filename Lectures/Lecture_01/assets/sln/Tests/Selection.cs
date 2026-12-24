using Xunit;

namespace Tests;

public class Selection
{
    #region if
    static string Difficulty(int minutes)
    {
        if (minutes <= 15)
            return "easy";
        else if (minutes <= 60)
            return "medium";
        else
            return "hard";
    }
    #endregion

    [Theory]
    [InlineData(5, "easy")]
    [InlineData(60, "medium")]
    [InlineData(90, "hard")]
    public void If(int minutes, string expected)
        => Assert.Equal(expected, Difficulty(minutes));

    [Fact]
    public void Ternary()
    {
        #region ternary
        var minutes = 5;
        var label = minutes <= 15 ? "quick" : "slow";

        Assert.Equal("quick", label);
        #endregion
    }

    static string CardName(int number)
    {
        #region switch
        switch (number)
        {
            case 13:
                return "King";
            case 12:
                return "Queen";
            case 11:
                return "Jack";
            case -1:                     // joker
                goto case 12;            // counts as a queen in this game
            default:
                return number.ToString();
        }
        #endregion
    }

    #region switch-expression
    static string CardNameShort(int number) => number switch
    {
        13 => "King",
        12 or -1 => "Queen",
        11 => "Jack",
        > 13 => throw new ArgumentOutOfRangeException(nameof(number)),
        _ => number.ToString()
    };
    #endregion

    [Theory]
    [InlineData(1, "1")]
    [InlineData(11, "Jack")]
    [InlineData(12, "Queen")]
    [InlineData(-1, "Queen")]
    [InlineData(13, "King")]
    public void Switch(int number, string expected)
    {
        Assert.Equal(expected, CardName(number));
        Assert.Equal(expected, CardNameShort(number));
    }

    [Fact]
    public void SwitchExpressionThrows()
        => Assert.Throws<ArgumentOutOfRangeException>(() => CardNameShort(14));
}
