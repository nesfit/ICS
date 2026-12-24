using System.Text;
using Xunit;

namespace Tests;

public class Texts
{
    [Fact]
    public void Immutable()
    {
        #region immutable
        var name = "soup";
        name.ToUpper();                  // the result is lost
        Assert.Equal("soup", name);

        name = name.ToUpper();           // a new string
        Assert.Equal("SOUP", name);
        #endregion
    }

    [Fact]
    public void Predict()
    {
        #region predict
        string name = "soup";
        name.ToUpper();
        // name is now...
        #endregion

        Assert.Equal("soup", name);
    }

    [Fact]
    public void Formatting()
    {
        #region formatting
        var name = "Lemonade";
        var minutes = 5;

        var text = $"{name}: {minutes} min";
        var path = @"C:\recipes\new";          // \ has no special meaning
        var json = """
            { "name": "Lemonade" }
            """;                               // quotes without escaping
        #endregion

        Assert.Equal("Lemonade: 5 min", text);
        Assert.Equal("C:\\recipes\\new", path);
        Assert.Equal("{ \"name\": \"Lemonade\" }", json);
    }

    [Fact]
    public void Builder()
    {
        #region builder
        var builder = new StringBuilder();

        for (var i = 1; i <= 3; i++)
            builder.Append(i).Append(' ');

        Assert.Equal("1 2 3 ", builder.ToString());
        #endregion
    }
}
