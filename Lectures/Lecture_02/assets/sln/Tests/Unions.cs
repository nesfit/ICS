using Examples;
using Xunit;

namespace Lecture02.Tests;

#region union
public record NotFound(string Name);

public union FindResult(Shape, NotFound);   // one of these types, nothing else
#endregion

public class Unions
{
    #region union-create
    static FindResult Find(string name)
    {
        if (name == "circle")
            return new Circle(1);

        return new NotFound(name);
    }
    #endregion

    [Fact]
    public void Switch()
    {
        #region union-use
        string text = Find("hexagon") switch
        {
            Shape shape => shape.Describe(),
            NotFound missing => $"There is no {missing.Name}"
        };
        #endregion

        Assert.Equal("There is no hexagon", text);
    }
}
