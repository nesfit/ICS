using System.Text;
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

    #region in
    static int Double(in int number)
    {
        // number = 19;          // error CS8331: read-only
        return number * 2;
    }
    #endregion

    [Fact]
    public void In() => Assert.Equal(16, Double(8));

    #region predict
    static void Foo(StringBuilder? builder)
    {
        builder?.Append("test");
        builder = null;
    }
    #endregion

    [Fact]
    public void Predict()
    {
        #region predict-call
        var sb = new StringBuilder();
        Foo(sb);
        string result = sb.ToString();   // "test", "", or an exception?
        #endregion

        Assert.Equal("test", result);
    }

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
    static void Split(string name, out string firstNames, out string lastName)
    {
        var i = name.LastIndexOf(' ');
        firstNames = name[..i];          // from the start to i
        lastName = name[(i + 1)..];      // from i + 1 to the end
    }
    #endregion

    [Fact]
    public void Out()
    {
        #region out-call
        Split("Stevie Ray Vaughan", out var first, out var last);

        Assert.Equal("Stevie Ray", first);
        Assert.Equal("Vaughan", last);
        #endregion

        #region try-parse
        if (int.TryParse("42", out var number))
            Assert.Equal(42, number);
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
