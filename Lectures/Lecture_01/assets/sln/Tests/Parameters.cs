using Xunit;

namespace Tests;

public class Parameters
{
    #region value
    static void Change(int number, List<string> names)
    {
        number = 100;            // changes only the local copy
        names.Add("Sugar");      // changes the shared object
        names = [];              // changes only the local reference
    }
    #endregion

    [Fact]
    public void Value()
    {
        #region value-call
        var number = 1;
        List<string> names = ["Lemon"];

        Change(number, names);

        Assert.Equal(1, number);
        Assert.Equal(["Lemon", "Sugar"], names);
        #endregion
    }

    #region ref
    static void Increment(ref int number) => number++;
    #endregion

    [Fact]
    public void Ref()
    {
        #region ref-call
        var count = 8;
        Increment(ref count);
        Assert.Equal(9, count);
        #endregion
    }

    #region out
    static bool TrySplit(string name, out string first, out string last)
    {
        var parts = name.Split(' ');
        first = parts[0];
        last = parts[^1];
        return parts.Length == 2;
    }
    #endregion

    [Fact]
    public void Out()
    {
        #region out-call
        if (TrySplit("Stevie Vaughan", out var first, out var last))
            Assert.Equal("Vaughan, Stevie", $"{last}, {first}");
        #endregion
    }

    #region params
    static int Sum(params int[] numbers)
    {
        var sum = 0;
        foreach (var number in numbers)
            sum += number;

        return sum;
    }
    #endregion

    [Fact]
    public void Params()
    {
        #region params-call
        Assert.Equal(6, Sum(1, 2, 3));
        Assert.Equal(0, Sum());
        #endregion
    }

    #region optional
    static string Describe(string name, int minutes = 10, bool vegan = false)
        => $"{name}, {minutes} min, vegan: {vegan}";
    #endregion

    [Fact]
    public void Optional()
    {
        #region optional-call
        Assert.Equal("Tea, 10 min, vegan: False", Describe("Tea"));
        Assert.Equal("Tea, 5 min, vegan: False", Describe("Tea", 5));
        Assert.Equal("Tea, 10 min, vegan: True", Describe("Tea", vegan: true));
        #endregion
    }
}
